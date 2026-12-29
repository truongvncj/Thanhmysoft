<template>
  <div class="min-h-screen bg-slate-50 p-4 sm:p-6">
    <div class="max-w-[1440px] mx-auto space-y-6">
      <!-- Header -->
      <div class="flex flex-col lg:flex-row justify-between items-start lg:items-center gap-4">
        <div>
          <div class="flex items-center gap-3">
            <h1 class="text-2xl font-bold text-slate-800">Log Hệ Thống</h1>
            <span class="px-2.5 py-1 bg-emerald-50 text-emerald-700 border border-emerald-200 rounded-full text-xs font-semibold">
              Lưu trữ {{ retentionDays }} ngày
            </span>
          </div>
          <p class="text-slate-500 text-sm mt-1">
            Báo cáo lịch sử đăng nhập (Thời điểm, Vị trí, IP, MAC máy) và nhật ký thao tác Thêm, Sửa, Xóa theo từng phần hành
          </p>
        </div>

        <div class="flex flex-wrap items-center gap-2.5">
          <button
            @click="exportToExcel"
            :disabled="exporting || totalCount === 0"
            class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 disabled:bg-slate-300 disabled:cursor-not-allowed text-white rounded-xl font-semibold text-sm shadow-sm flex items-center gap-2 transition-colors"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
            </svg>
            {{ exporting ? 'Đang xuất...' : 'Xuất Excel' }}
          </button>

          <button
            @click="cleanupOldLogs"
            :disabled="cleaning"
            class="px-4 py-2 bg-amber-50 hover:bg-amber-100 text-amber-700 border border-amber-200 rounded-xl font-semibold text-sm flex items-center gap-2 transition-colors"
            title="Xóa các bản ghi log cũ hơn 30 ngày"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
            </svg>
            {{ cleaning ? 'Đang dọn...' : 'Dọn log >30 ngày' }}
          </button>

          <NuxtLink
            to="/admin"
            class="flex items-center gap-2 text-blue-600 bg-blue-50 px-4 py-2 rounded-xl font-semibold text-sm hover:bg-blue-100 transition-colors"
          >
            <svg xmlns="http://www.w3.org/2000/svg" class="h-4 w-4" viewBox="0 0 20 20" fill="currentColor">
              <path fill-rule="evenodd" d="M9.707 16.707a1 1 0 01-1.414 0l-6-6a1 1 0 010-1.414l6-6a1 1 0 011.414 1.414L5.414 9H17a1 1 0 110 2H5.414l4.293 4.293a1 1 0 010 1.414z" clip-rule="evenodd" />
            </svg>
            Quay lại Admin
          </NuxtLink>
        </div>
      </div>

      <!-- KPI Summary Cards -->
      <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3">
        <div class="bg-white rounded-xl border border-slate-200 p-4 shadow-sm">
          <p class="text-xs font-semibold text-slate-500 uppercase">Tổng Log</p>
          <p class="text-2xl font-bold text-slate-800 mt-1">{{ summary.totalLogs }}</p>
          <p class="text-xs text-slate-400 mt-0.5">{{ summary.uniqueUsers }} user hoạt động</p>
        </div>
        <div class="bg-white rounded-xl border border-purple-100 p-4 shadow-sm">
          <p class="text-xs font-semibold text-purple-600 uppercase">Đăng nhập OK</p>
          <p class="text-2xl font-bold text-purple-700 mt-1">{{ summary.loginSuccessCount }}</p>
          <p class="text-xs text-slate-400 mt-0.5">Phiên thành công</p>
        </div>
        <div class="bg-white rounded-xl border border-rose-100 p-4 shadow-sm">
          <p class="text-xs font-semibold text-rose-600 uppercase">Đăng nhập lỗi</p>
          <p class="text-2xl font-bold text-rose-600 mt-1">{{ summary.loginFailedCount }}</p>
          <p class="text-xs text-slate-400 mt-0.5">Cần lưu ý</p>
        </div>
        <div class="bg-white rounded-xl border border-emerald-100 p-4 shadow-sm">
          <p class="text-xs font-semibold text-emerald-600 uppercase">Thêm mới</p>
          <p class="text-2xl font-bold text-emerald-700 mt-1">{{ summary.createCount }}</p>
          <p class="text-xs text-slate-400 mt-0.5">Thao tác tạo</p>
        </div>
        <div class="bg-white rounded-xl border border-blue-100 p-4 shadow-sm">
          <p class="text-xs font-semibold text-blue-600 uppercase">Sửa / Cập nhật</p>
          <p class="text-2xl font-bold text-blue-700 mt-1">{{ summary.updateCount }}</p>
          <p class="text-xs text-slate-400 mt-0.5">Thao tác sửa</p>
        </div>
        <div class="bg-white rounded-xl border border-red-100 p-4 shadow-sm">
          <p class="text-xs font-semibold text-red-600 uppercase">Xóa</p>
          <p class="text-2xl font-bold text-red-600 mt-1">{{ summary.deleteCount }}</p>
          <p class="text-xs text-slate-400 mt-0.5">Thao tác xóa</p>
        </div>
      </div>

      <!-- Main Card -->
      <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
        <!-- Category Tabs -->
        <div class="flex flex-wrap items-center justify-between gap-3 px-5 pt-4 border-b border-slate-200 bg-slate-50/70">
          <div class="flex items-center gap-1 overflow-x-auto">
            <button
              v-for="tab in categoryTabs"
              :key="tab.value"
              @click="selectCategory(tab.value)"
              :class="[
                'px-4 py-2.5 text-sm font-semibold border-b-2 transition-colors whitespace-nowrap',
                filters.category === tab.value
                  ? 'border-blue-600 text-blue-700 bg-white rounded-t-lg'
                  : 'border-transparent text-slate-500 hover:text-slate-800'
              ]"
            >
              {{ tab.label }}
            </button>
          </div>

          <!-- Quick Date Presets -->
          <div class="flex items-center gap-1.5 pb-2">
            <span class="text-xs text-slate-400 mr-1">Nhanh:</span>
            <button
              v-for="preset in datePresets"
              :key="preset.days"
              @click="applyDatePreset(preset.days)"
              class="px-2.5 py-1 text-xs font-semibold rounded-lg border border-slate-200 bg-white text-slate-600 hover:bg-blue-50 hover:text-blue-600 hover:border-blue-200 transition-colors"
            >
              {{ preset.label }}
            </button>
          </div>
        </div>

        <!-- Filter Form -->
        <div class="p-4 sm:p-5 border-b border-slate-100 bg-white">
          <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-3 items-end">
            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Từ ngày</label>
              <input
                v-model="filters.fromDate"
                type="date"
                class="w-full px-3 py-2 text-sm border border-slate-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:outline-none"
              />
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Đến ngày</label>
              <input
                v-model="filters.toDate"
                type="date"
                class="w-full px-3 py-2 text-sm border border-slate-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:outline-none"
              />
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Phần hành</label>
              <select
                v-model="filters.module"
                class="w-full px-3 py-2 text-sm border border-slate-300 rounded-xl bg-white focus:ring-2 focus:ring-blue-500 focus:outline-none"
              >
                <option value="All">-- Tất cả phần hành --</option>
                <option v-for="mod in modules" :key="mod" :value="mod">{{ mod }}</option>
              </select>
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Loại thao tác</label>
              <select
                v-model="filters.actionType"
                class="w-full px-3 py-2 text-sm border border-slate-300 rounded-xl bg-white focus:ring-2 focus:ring-blue-500 focus:outline-none"
              >
                <option value="All">-- Tất cả --</option>
                <option value="Login">Đăng nhập (Thành công)</option>
                <option value="LoginFailed">Đăng nhập (Thất bại)</option>
                <option value="Create">Thêm mới</option>
                <option value="Update">Sửa / Cập nhật</option>
                <option value="Delete">Xóa</option>
              </select>
            </div>

            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Tìm kiếm (User / Doc ID / IP / MAC)</label>
              <input
                v-model="filters.search"
                @keyup.enter="applyFilters"
                type="text"
                placeholder="Username, Số Doc, IP, MAC..."
                class="w-full px-3 py-2 text-sm border border-slate-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:outline-none"
              />
            </div>

            <div class="flex gap-2">
              <button
                @click="applyFilters"
                class="flex-1 px-4 py-2 bg-blue-600 hover:bg-blue-700 text-white text-sm font-bold rounded-xl shadow-sm transition-colors"
              >
                Lọc
              </button>
              <button
                @click="resetFilters"
                class="px-3 py-2 bg-slate-100 hover:bg-slate-200 text-slate-600 text-sm font-semibold rounded-xl transition-colors"
                title="Đặt lại bộ lọc"
              >
                Đặt lại
              </button>
            </div>
          </div>
        </div>

        <!-- Loading -->
        <div v-if="loading" class="p-12 text-center text-slate-500">
          <div class="animate-spin rounded-full h-10 w-10 border-b-2 border-blue-600 mx-auto mb-3"></div>
          <p class="text-sm">Đang tải dữ liệu log hệ thống...</p>
        </div>

        <!-- Empty -->
        <div v-else-if="logs.length === 0" class="p-14 text-center text-slate-500">
          <svg class="w-14 h-14 mx-auto text-slate-300 mb-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
          <p class="font-semibold text-slate-600">Không có dữ liệu log trong khoảng thời gian này</p>
          <p class="text-xs text-slate-400 mt-1">Thử mở rộng khoảng ngày hoặc thay đổi điều kiện lọc</p>
        </div>

        <!-- Content -->
        <div v-else>
          <!-- Mobile Cards -->
          <div class="grid grid-cols-1 gap-3 p-4 lg:hidden">
            <div
              v-for="item in logs"
              :key="'mob-' + item.id"
              class="bg-white border border-slate-200 rounded-xl p-4 shadow-sm space-y-2.5"
            >
              <div class="flex justify-between items-start gap-2">
                <div>
                  <div class="text-xs text-slate-500 font-mono">{{ formatDateTime(item.createdAt) }}</div>
                  <div class="font-bold text-slate-800 mt-0.5">
                    {{ item.username || 'Hệ thống' }}
                    <span v-if="item.userDisplayName" class="font-normal text-slate-500 text-xs">({{ item.userDisplayName }})</span>
                  </div>
                </div>
                <span :class="getActionBadgeClass(item.actionType)" class="px-2.5 py-1 rounded-full text-xs font-bold whitespace-nowrap">
                  {{ getActionLabel(item.actionType) }}
                </span>
              </div>

              <div class="flex flex-wrap gap-1.5 text-xs">
                <span class="px-2 py-0.5 rounded bg-slate-100 text-slate-700 font-semibold">{{ item.module }}</span>
                <span v-if="item.docId" class="px-2 py-0.5 rounded bg-blue-50 text-blue-700 font-mono font-semibold">Doc/ID: {{ item.docId }}</span>
                <span v-if="item.userRole" class="px-2 py-0.5 rounded bg-indigo-50 text-indigo-700">{{ item.userRole }}</span>
              </div>

              <p class="text-sm text-slate-700">{{ item.summary }}</p>

              <div class="text-xs text-slate-500 space-y-1 pt-2 border-t border-slate-100">
                <div><span class="font-semibold">Vị trí:</span> {{ item.location || '-' }}</div>
                <div class="flex flex-wrap gap-3">
                  <span><span class="font-semibold">IP:</span> <span class="font-mono">{{ item.ipAddress || '-' }}</span></span>
                  <span><span class="font-semibold">MAC:</span> <span class="font-mono">{{ item.macAddress || '-' }}</span></span>
                </div>
                <div v-if="item.deviceInfo"><span class="font-semibold">Thiết bị:</span> {{ item.deviceInfo }}</div>
              </div>

              <div class="pt-2 flex justify-end">
                <button @click="openDetailModal(item)" class="text-xs font-semibold text-blue-600 bg-blue-50 hover:bg-blue-100 px-3 py-1.5 rounded-lg">
                  Xem chi tiết
                </button>
              </div>
            </div>
          </div>

          <!-- Desktop Table -->
          <div class="overflow-x-auto hidden lg:block">
            <table class="min-w-full divide-y divide-slate-200 text-sm">
              <thead class="bg-slate-50 text-xs uppercase text-slate-500 font-bold">
                <tr>
                  <th class="px-4 py-3.5 text-left whitespace-nowrap">Thời gian</th>
                  <th class="px-4 py-3.5 text-left whitespace-nowrap">User (Username)</th>
                  <th class="px-4 py-3.5 text-left whitespace-nowrap">Phần hành</th>
                  <th class="px-4 py-3.5 text-center whitespace-nowrap">Hành động</th>
                  <th class="px-4 py-3.5 text-left whitespace-nowrap">Số Doc / ID</th>
                  <th class="px-4 py-3.5 text-left whitespace-nowrap">Vị trí</th>
                  <th class="px-4 py-3.5 text-left whitespace-nowrap">IP / MAC máy</th>
                  <th class="px-4 py-3.5 text-left">Tác động / Mô tả</th>
                  <th class="px-4 py-3.5 text-center whitespace-nowrap">Chi tiết</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-100 bg-white">
                <tr v-for="item in logs" :key="item.id" class="hover:bg-slate-50/80 transition-colors">
                  <td class="px-4 py-3 whitespace-nowrap font-mono text-xs text-slate-600">
                    {{ formatDateTime(item.createdAt) }}
                  </td>
                  <td class="px-4 py-3 whitespace-nowrap">
                    <div class="font-bold text-slate-800">{{ item.username || 'Hệ thống' }}</div>
                    <div class="text-xs text-slate-500 flex items-center gap-1.5">
                      <span v-if="item.userDisplayName">{{ item.userDisplayName }}</span>
                      <span v-if="item.userRole" class="px-1.5 py-0.5 bg-slate-100 text-slate-600 rounded text-[10px] font-semibold">{{ item.userRole }}</span>
                    </div>
                  </td>
                  <td class="px-4 py-3 whitespace-nowrap">
                    <span class="px-2.5 py-1 rounded-lg bg-slate-100 text-slate-700 text-xs font-semibold">
                      {{ item.module }}
                    </span>
                  </td>
                  <td class="px-4 py-3 text-center whitespace-nowrap">
                    <span :class="getActionBadgeClass(item.actionType)" class="inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold">
                      {{ getActionLabel(item.actionType) }}
                    </span>
                  </td>
                  <td class="px-4 py-3 whitespace-nowrap">
                    <span v-if="item.docId" class="inline-block px-2 py-0.5 bg-blue-50 text-blue-700 border border-blue-100 rounded font-mono text-xs font-semibold max-w-[170px] truncate" :title="item.docId">
                      {{ item.docId }}
                    </span>
                    <span v-else class="text-slate-300">-</span>
                  </td>
                  <td class="px-4 py-3 text-xs text-slate-700 max-w-[180px]">
                    <div class="truncate" :title="item.location">{{ item.location || '-' }}</div>
                    <div v-if="item.deviceInfo" class="text-[11px] text-slate-400 truncate">{{ item.deviceInfo }}</div>
                  </td>
                  <td class="px-4 py-3 whitespace-nowrap text-xs">
                    <div class="font-mono text-slate-700">IP: {{ item.ipAddress || '-' }}</div>
                    <div class="font-mono text-[11px] text-slate-500">MAC: {{ item.macAddress || '-' }}</div>
                  </td>
                  <td class="px-4 py-3 text-xs text-slate-700 max-w-[280px]">
                    <div class="line-clamp-2" :title="item.summary">{{ item.summary }}</div>
                  </td>
                  <td class="px-4 py-3 text-center whitespace-nowrap">
                    <button
                      @click="openDetailModal(item)"
                      class="px-2.5 py-1 bg-blue-50 hover:bg-blue-100 text-blue-600 rounded-lg text-xs font-semibold transition-colors"
                    >
                      Xem
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- Pagination -->
          <div class="px-5 py-4 border-t border-slate-200 bg-slate-50/70 flex flex-col sm:flex-row justify-between items-center gap-3 text-sm">
            <div class="text-slate-600 text-xs sm:text-sm">
              Hiển thị <strong>{{ (page - 1) * pageSize + 1 }}</strong> - <strong>{{ Math.min(page * pageSize, totalCount) }}</strong> trong tổng số <strong>{{ totalCount }}</strong> bản ghi
            </div>
            <div class="flex items-center gap-2">
              <select
                v-model.number="pageSize"
                @change="onPageSizeChange"
                class="px-2.5 py-1.5 text-xs border border-slate-300 rounded-lg bg-white"
              >
                <option :value="25">25 / trang</option>
                <option :value="50">50 / trang</option>
                <option :value="100">100 / trang</option>
                <option :value="200">200 / trang</option>
              </select>

              <button
                @click="goToPage(page - 1)"
                :disabled="page <= 1"
                class="px-3 py-1.5 rounded-lg border border-slate-300 bg-white text-slate-700 text-xs font-semibold hover:bg-slate-100 disabled:opacity-40 disabled:cursor-not-allowed"
              >
                Trước
              </button>
              <span class="px-2 text-xs font-semibold text-slate-700">
                Trang {{ page }} / {{ Math.max(totalPages, 1) }}
              </span>
              <button
                @click="goToPage(page + 1)"
                :disabled="page >= totalPages"
                class="px-3 py-1.5 rounded-lg border border-slate-300 bg-white text-slate-700 text-xs font-semibold hover:bg-slate-100 disabled:opacity-40 disabled:cursor-not-allowed"
              >
                Sau
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Detail Modal -->
    <div
      v-if="selectedLog"
      @click.self="selectedLog = null"
      class="fixed inset-0 z-50 bg-slate-900/60 backdrop-blur-sm flex items-center justify-center p-4"
    >
      <div class="bg-white rounded-2xl shadow-2xl w-full max-w-2xl max-h-[90vh] overflow-hidden flex flex-col border border-slate-200">
        <div class="px-6 py-4 bg-slate-50 border-b border-slate-200 flex justify-between items-center">
          <div>
            <h3 class="text-lg font-bold text-slate-800">Chi tiết Log #{{ selectedLog.id }}</h3>
            <p class="text-xs text-slate-500 mt-0.5">{{ formatDateTime(selectedLog.createdAt) }}</p>
          </div>
          <button @click="selectedLog = null" class="text-slate-400 hover:text-slate-700 p-1">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>

        <div class="p-6 overflow-y-auto space-y-4 text-sm">
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 bg-slate-50 p-4 rounded-xl border border-slate-100">
            <div>
              <span class="text-xs text-slate-500 block">Username / Người dùng</span>
              <span class="font-bold text-slate-800">{{ selectedLog.username }}</span>
              <span v-if="selectedLog.userDisplayName" class="text-slate-600"> ({{ selectedLog.userDisplayName }})</span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">Vai trò / Chức danh</span>
              <span class="font-semibold text-slate-800">{{ selectedLog.userRole || '-' }}</span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">Phần hành & Hành động</span>
              <span class="font-semibold text-slate-800">{{ selectedLog.module }}</span>
              <span :class="getActionBadgeClass(selectedLog.actionType)" class="ml-2 px-2 py-0.5 rounded-full text-xs font-bold">
                {{ getActionLabel(selectedLog.actionType) }}
              </span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">Số Doc / ID tác động</span>
              <span class="font-mono font-bold text-blue-700">{{ selectedLog.docId || '-' }}</span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">Vị trí</span>
              <span class="font-medium text-slate-800">{{ selectedLog.location || '-' }}</span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">Thiết bị / Trình duyệt</span>
              <span class="font-medium text-slate-800">{{ selectedLog.deviceInfo || '-' }}</span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">Địa chỉ IP</span>
              <span class="font-mono font-semibold text-slate-800">{{ selectedLog.ipAddress || '-' }}</span>
            </div>
            <div>
              <span class="text-xs text-slate-500 block">MAC máy / Định danh máy</span>
              <span class="font-mono font-semibold text-slate-800">{{ selectedLog.macAddress || '-' }}</span>
            </div>
            <div class="sm:col-span-2">
              <span class="text-xs text-slate-500 block">API Endpoint & Trạng thái</span>
              <span class="font-mono text-xs bg-white px-2 py-1 rounded border border-slate-200 inline-block mt-0.5">
                {{ selectedLog.httpMethod }} {{ selectedLog.requestPath }} → HTTP {{ selectedLog.statusCode }}
              </span>
            </div>
          </div>

          <div>
            <span class="text-xs font-semibold text-slate-500 uppercase block mb-1">Mô tả tác động</span>
            <p class="p-3 bg-blue-50/50 border border-blue-100 rounded-xl text-slate-800">{{ selectedLog.summary }}</p>
          </div>

          <div v-if="selectedLog.detailJson">
            <span class="text-xs font-semibold text-slate-500 uppercase block mb-1">Dữ liệu chi tiết (đã ẩn mật khẩu)</span>
            <pre class="p-4 bg-slate-900 text-emerald-300 rounded-xl text-xs overflow-x-auto max-h-72 font-mono leading-relaxed">{{ formatDetailJson(selectedLog.detailJson) }}</pre>
          </div>
        </div>

        <div class="px-6 py-3.5 bg-slate-50 border-t border-slate-200 flex justify-end">
          <button @click="selectedLog = null" class="px-5 py-2 bg-slate-800 hover:bg-slate-900 text-white rounded-xl text-sm font-semibold">
            Đóng
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import * as XLSX from 'xlsx'

definePageMeta({
  layout: false,
  title: 'Log Hệ Thống'
})

const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl

const formatInputDate = (date) => {
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

const today = new Date()
const sevenDaysAgo = new Date(today)
sevenDaysAgo.setDate(today.getDate() - 7)

const filters = reactive({
  fromDate: formatInputDate(sevenDaysAgo),
  toDate: formatInputDate(today),
  category: 'All',
  module: 'All',
  actionType: 'All',
  search: ''
})

const categoryTabs = [
  { value: 'All', label: 'Tất cả Log' },
  { value: 'Login', label: 'Log Đăng nhập' },
  { value: 'Operation', label: 'Log Thao tác Phần hành' }
]

const datePresets = [
  { label: 'Hôm nay', days: 0 },
  { label: '7 ngày', days: 7 },
  { label: '15 ngày', days: 15 },
  { label: '30 ngày', days: 30 }
]

const loading = ref(true)
const exporting = ref(false)
const cleaning = ref(false)
const logs = ref([])
const modules = ref([])
const totalCount = ref(0)
const page = ref(1)
const pageSize = ref(50)
const totalPages = ref(1)
const retentionDays = ref(30)
const selectedLog = ref(null)

const summary = ref({
  totalLogs: 0,
  loginSuccessCount: 0,
  loginFailedCount: 0,
  createCount: 0,
  updateCount: 0,
  deleteCount: 0,
  uniqueUsers: 0
})

const buildQueryParams = (includePagination = true) => {
  const params = new URLSearchParams()
  if (filters.fromDate) params.set('fromDate', filters.fromDate)
  if (filters.toDate) params.set('toDate', filters.toDate)
  if (filters.category && filters.category !== 'All') params.set('category', filters.category)
  if (filters.module && filters.module !== 'All') params.set('module', filters.module)
  if (filters.actionType && filters.actionType !== 'All') params.set('actionType', filters.actionType)
  if (filters.search.trim()) params.set('search', filters.search.trim())
  if (includePagination) {
    params.set('page', String(page.value))
    params.set('pageSize', String(pageSize.value))
  }
  return params.toString()
}

const fetchLogs = async () => {
  loading.value = true
  try {
    const qs = buildQueryParams(true)
    const res = await $fetch(`${apiBase}/SystemLogs?${qs}`)
    logs.value = res.items || []
    totalCount.value = res.totalCount || 0
    totalPages.value = res.totalPages || 1
    retentionDays.value = res.retentionDays || 30
    modules.value = res.modules || []
    summary.value = res.summary || {
      totalLogs: 0,
      loginSuccessCount: 0,
      loginFailedCount: 0,
      createCount: 0,
      updateCount: 0,
      deleteCount: 0,
      uniqueUsers: 0
    }
  } catch (err) {
    console.error('Lỗi tải Log Hệ Thống:', err)
    logs.value = []
  } finally {
    loading.value = false
  }
}

const selectCategory = (val) => {
  filters.category = val
  if (val === 'Login') {
    filters.module = 'All'
    if (!['All', 'Login', 'LoginFailed'].includes(filters.actionType)) {
      filters.actionType = 'All'
    }
  } else if (val === 'Operation') {
    if (['Login', 'LoginFailed'].includes(filters.actionType)) {
      filters.actionType = 'All'
    }
  }
  page.value = 1
  fetchLogs()
}

const applyDatePreset = (days) => {
  const end = new Date()
  const start = new Date()
  start.setDate(end.getDate() - days)
  filters.fromDate = formatInputDate(start)
  filters.toDate = formatInputDate(end)
  page.value = 1
  fetchLogs()
}

const applyFilters = () => {
  page.value = 1
  fetchLogs()
}

const resetFilters = () => {
  const end = new Date()
  const start = new Date()
  start.setDate(end.getDate() - 7)
  filters.fromDate = formatInputDate(start)
  filters.toDate = formatInputDate(end)
  filters.category = 'All'
  filters.module = 'All'
  filters.actionType = 'All'
  filters.search = ''
  page.value = 1
  fetchLogs()
}

const goToPage = (p) => {
  if (p < 1 || p > totalPages.value) return
  page.value = p
  fetchLogs()
}

const onPageSizeChange = () => {
  page.value = 1
  fetchLogs()
}

const openDetailModal = (item) => {
  selectedLog.value = item
}

const formatDateTime = (val) => {
  if (!val) return '-'
  const d = new Date(val)
  if (isNaN(d.getTime())) return val
  const pad = (n) => String(n).padStart(2, '0')
  return `${pad(d.getDate())}/${pad(d.getMonth() + 1)}/${d.getFullYear()} ${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`
}

const getActionLabel = (actionType) => {
  switch (actionType) {
    case 'Login': return 'Đăng nhập'
    case 'LoginFailed': return 'Đăng nhập lỗi'
    case 'Create': return 'Thêm mới'
    case 'Update': return 'Cập nhật'
    case 'Delete': return 'Xóa'
    default: return actionType || '-'
  }
}

const getActionBadgeClass = (actionType) => {
  switch (actionType) {
    case 'Login': return 'bg-purple-100 text-purple-700 border border-purple-200'
    case 'LoginFailed': return 'bg-rose-100 text-rose-700 border border-rose-200'
    case 'Create': return 'bg-emerald-100 text-emerald-700 border border-emerald-200'
    case 'Update': return 'bg-blue-100 text-blue-700 border border-blue-200'
    case 'Delete': return 'bg-red-100 text-red-700 border border-red-200'
    default: return 'bg-slate-100 text-slate-700 border border-slate-200'
  }
}

const formatDetailJson = (raw) => {
  if (!raw) return ''
  try {
    const parsed = JSON.parse(raw)
    // Try pretty-printing nested stringified request/response JSON
    if (parsed && typeof parsed === 'object') {
      if (typeof parsed.request === 'string') {
        try { parsed.request = JSON.parse(parsed.request) } catch {}
      }
      if (typeof parsed.response === 'string') {
        try { parsed.response = JSON.parse(parsed.response) } catch {}
      }
    }
    return JSON.stringify(parsed, null, 2)
  } catch {
    return raw
  }
}

const exportToExcel = async () => {
  exporting.value = true
  try {
    const qs = buildQueryParams(false)
    const rows = await $fetch(`${apiBase}/SystemLogs/export?${qs}`)
    if (!rows || rows.length === 0) {
      alert('Không có dữ liệu để xuất Excel.')
      return
    }

    const excelData = rows.map((item, idx) => ({
      'STT': idx + 1,
      'Thời gian': formatDateTime(item.createdAt),
      'Nhóm Log': item.logCategory === 'Login' ? 'Đăng nhập' : 'Thao tác',
      'Phần hành': item.module,
      'Hành động': getActionLabel(item.actionType),
      'Username': item.username,
      'Tên hiển thị': item.userDisplayName,
      'Vai trò': item.userRole,
      'Số Doc / ID': item.docId,
      'Vị trí': item.location,
      'Địa chỉ IP': item.ipAddress,
      'MAC máy': item.macAddress,
      'Thiết bị': item.deviceInfo,
      'Trạng thái': item.isSuccess ? 'Thành công' : `Thất bại (${item.statusCode})`,
      'Tác động / Mô tả': item.summary,
      'Endpoint': `${item.httpMethod} ${item.requestPath}`
    }))

    const ws = XLSX.utils.json_to_sheet(excelData)
    const wb = XLSX.utils.book_new()
    XLSX.utils.book_append_sheet(wb, ws, 'LogHeThong')
    XLSX.writeFile(wb, `Log_He_Thong_${filters.fromDate}_den_${filters.toDate}.xlsx`)
  } catch (err) {
    console.error('Lỗi xuất Excel:', err)
    alert('Không thể xuất Excel!')
  } finally {
    exporting.value = false
  }
}

const cleanupOldLogs = async () => {
  if (!await confirm(`Bạn có chắc muốn xóa các bản ghi log cũ hơn ${retentionDays.value} ngày?`)) return
  cleaning.value = true
  try {
    const res = await $fetch(`${apiBase}/SystemLogs/cleanup?days=${retentionDays.value}`, {
      method: 'POST'
    })
    alert(res.message || 'Đã dọn dẹp log cũ thành công.')
    await fetchLogs()
  } catch (err) {
    console.error(err)
    alert('Có lỗi khi dọn log cũ.')
  } finally {
    cleaning.value = false
  }
}

onMounted(() => {
  fetchLogs()
})
</script>
