export default defineNuxtPlugin(() => {
  if (!process.client) return

  // Tạo mã định danh thiết bị cố định trên trình duyệt (dùng bổ sung khi truy cập qua WAN không lấy được MAC LAN)
  const getOrCreateDeviceId = () => {
    try {
      let id = localStorage.getItem('tm_device_id')
      if (!id) {
        const rand = (typeof crypto !== 'undefined' && crypto.randomUUID)
          ? crypto.randomUUID().replace(/-/g, '').slice(0, 12).toUpperCase()
          : (Date.now().toString(16) + Math.random().toString(16).slice(2, 10)).slice(0, 12).toUpperCase()
        id = `DEV-${rand}`
        localStorage.setItem('tm_device_id', id)
      }
      return id
    } catch {
      return ''
    }
  }

  // Lấy tọa độ GPS thụ động nếu người dùng đã cấp quyền trước đó (không hiện popup làm phiền)
  let cachedGeoCoords = ''
  const tryLoadPassiveGeolocation = () => {
    try {
      if (!navigator.geolocation || !navigator.permissions) return
      navigator.permissions.query({ name: 'geolocation' }).then((status) => {
        if (status.state === 'granted') {
          navigator.geolocation.getCurrentPosition(
            (pos) => {
              const lat = pos.coords.latitude.toFixed(5)
              const lng = pos.coords.longitude.toFixed(5)
              cachedGeoCoords = `${lat},${lng}`
            },
            () => {},
            { maximumAge: 600000, timeout: 3000 }
          )
        }
      }).catch(() => {})
    } catch {
      // Ignore
    }
  }
  tryLoadPassiveGeolocation()

  const safeParseJson = (key) => {
    try {
      const raw = localStorage.getItem(key)
      return raw ? JSON.parse(raw) : null
    } catch {
      return null
    }
  }

  const getCurrentAuditContext = () => {
    const pathname = window.location?.pathname || '/'
    const adminInfo = safeParseJson('admin_info')
    const empInfo = safeParseJson('employee_info')
    const empKho = safeParseJson('employee_khohang')
    const carrierMaNvt = localStorage.getItem('carrier_maNvt') || ''
    const carrierTenNvt = localStorage.getItem('carrier_tenNvt') || ''
    const driverSothe = localStorage.getItem('driver_sothe') || ''
    const driverTen = localStorage.getItem('driver_ten') || ''
    const driverTenNvt = localStorage.getItem('driver_tenNvt') || ''

    let user = ''
    let userName = ''
    let role = ''
    let location = ''

    const pickAdmin = () => {
      if (!adminInfo) return false
      user = adminInfo.name || adminInfo.username || 'Tr'
      userName = adminInfo.tnv || adminInfo.name || 'Admin'
      role = adminInfo.chucdanh || 'Admin'
      location = 'Trang Admin'
      return true
    }

    const pickEmployee = () => {
      if (!empInfo) return false
      user = empInfo.mnv || ''
      userName = empInfo.tnv || ''
      role = empInfo.chucdanh || empInfo.vitri || 'Nhân viên'
      location = empKho?.name ? `Kho: ${empKho.name}` : 'Màn hình Nhân viên'
      return true
    }

    const pickCarrier = () => {
      if (!carrierMaNvt) return false
      user = carrierMaNvt
      userName = carrierTenNvt
      role = 'Nhà vận tải'
      location = 'Cổng Nhà vận tải'
      return true
    }

    const pickDriver = () => {
      if (!driverSothe) return false
      user = driverSothe
      userName = driverTen
      role = 'Lái xe'
      location = driverTenNvt ? `Cổng Lái xe - ${driverTenNvt}` : 'Cổng Lái xe'
      return true
    }

    if (pathname.startsWith('/admin') || pathname.startsWith('/nhavantais')) {
      pickAdmin() || pickEmployee()
    } else if (pathname.startsWith('/nhanvien')) {
      pickEmployee() || pickAdmin()
    } else if (pathname.startsWith('/carrier')) {
      pickCarrier() || pickAdmin()
    } else if (pathname.startsWith('/driver')) {
      pickDriver() || pickEmployee()
    } else {
      pickAdmin() || pickEmployee() || pickCarrier() || pickDriver()
    }

    if (cachedGeoCoords) {
      location = location ? `${location} [GPS: ${cachedGeoCoords}]` : `GPS: ${cachedGeoCoords}`
    }

    return {
      user,
      userName,
      role,
      location,
      page: pathname,
      deviceId: getOrCreateDeviceId()
    }
  }

  const originalFetch = window.fetch.bind(window)

  window.fetch = (input, init = {}) => {
    try {
      const urlStr = typeof input === 'string'
        ? input
        : (input instanceof URL ? input.toString() : (input?.url || ''))

      const isApiCall = urlStr.startsWith('/api/') || urlStr.includes('/api/')
      if (isApiCall) {
        const ctx = getCurrentAuditContext()
        const headers = new Headers(
          init?.headers || (typeof Request !== 'undefined' && input instanceof Request ? input.headers : undefined)
        )

        if (ctx.user && !headers.has('X-Audit-User')) {
          headers.set('X-Audit-User', encodeURIComponent(ctx.user))
        }
        if (ctx.userName && !headers.has('X-Audit-UserName')) {
          headers.set('X-Audit-UserName', encodeURIComponent(ctx.userName))
        }
        if (ctx.role && !headers.has('X-Audit-Role')) {
          headers.set('X-Audit-Role', encodeURIComponent(ctx.role))
        }
        if (ctx.location && !headers.has('X-Audit-Location')) {
          headers.set('X-Audit-Location', encodeURIComponent(ctx.location))
        }
        if (ctx.page && !headers.has('X-Audit-Page')) {
          headers.set('X-Audit-Page', encodeURIComponent(ctx.page))
        }
        if (ctx.deviceId && !headers.has('X-Device-Id')) {
          headers.set('X-Device-Id', encodeURIComponent(ctx.deviceId))
        }

        return originalFetch(input, { ...init, headers })
      }
    } catch {
      // Không làm ảnh hưởng luồng gọi API chính nếu có lỗi tạo header
    }

    return originalFetch(input, init)
  }
})
