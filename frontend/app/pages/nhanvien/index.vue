<template>
  <div class="min-h-screen bg-slate-50 flex flex-col">
    <header class="bg-white shadow-sm px-4 py-2 sm:px-6 sm:py-3 flex justify-between items-center sticky top-0 z-10 border-b border-slate-100">
      <div class="flex flex-col sm:flex-row sm:items-baseline gap-1 sm:gap-3">
        <h1 class="text-lg sm:text-xl font-bold text-slate-800 tracking-tight">{{ nhanvienInfo?.vitri }} {{ nhanvienInfo?.chucdanh }}</h1>
        <p class="text-xs sm:text-sm text-slate-500">Xin chào, <span class="font-semibold text-slate-700">{{ nhanvienInfo?.tnv }}</span> | Kho: <span class="font-semibold text-blue-600">{{ khohangInfo?.name }}</span></p>
      </div>
      <button @click="logout" class="flex-shrink-0 flex items-center gap-1.5 text-sm font-semibold text-red-600 bg-red-50 hover:bg-red-100 px-3 py-2 sm:px-4 sm:py-2.5 rounded-lg sm:rounded-xl transition-all duration-200">
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"></path></svg>
        <span class="hidden sm:inline">Đăng xuất</span>
        <span class="sm:hidden">Thoát</span>
      </button>
    </header>

    <!-- Flex container for Sidebar & Main Content -->
    <div class="flex flex-1 w-full max-w-[1400px] mx-auto overflow-hidden">
      <!-- Sidebar (Desktop) -->
      <aside class="hidden md:flex flex-col w-64 bg-white border-r border-slate-200">
        <nav class="flex-1 overflow-y-auto py-4">
          <ul class="space-y-1 px-3">
            <li>
              <button @click="activeMenu = 'dashboard'" :class="[activeMenu === 'dashboard' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'dashboard' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
                </svg>
                <span class="truncate">Danh sách xe trong sân</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'nhaphang'" :class="[activeMenu === 'nhaphang' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center justify-between px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <span class="flex items-center min-w-0">
                  <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'nhaphang' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12" />
                  </svg>
                  <span class="truncate">Nhập hàng</span>
                </span>
                <span v-if="nhapHangVehicles.length > 0" class="ml-2 py-0.5 px-2 rounded-full text-xs font-bold" :class="activeMenu === 'nhaphang' ? 'bg-blue-100 text-blue-700' : 'bg-slate-100 text-slate-600'">{{ nhapHangVehicles.length }}</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'xuathang'" :class="[activeMenu === 'xuathang' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center justify-between px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <span class="flex items-center min-w-0">
                  <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'xuathang' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
                  </svg>
                  <span class="truncate">Xuất hàng</span>
                </span>
                <span v-if="xuatHangVehicles.length > 0" class="ml-2 py-0.5 px-2 rounded-full text-xs font-bold" :class="activeMenu === 'xuathang' ? 'bg-blue-100 text-blue-700' : 'bg-slate-100 text-slate-600'">{{ xuatHangVehicles.length }}</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'nhapvo'" :class="[activeMenu === 'nhapvo' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center justify-between px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <span class="flex items-center min-w-0">
                  <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'nhapvo' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4" />
                  </svg>
                  <span class="truncate">Nhập vỏ</span>
                </span>
                <span v-if="nhapVoVehicles.length > 0" class="ml-2 py-0.5 px-2 rounded-full text-xs font-bold" :class="activeMenu === 'nhapvo' ? 'bg-blue-100 text-blue-700' : 'bg-slate-100 text-slate-600'">{{ nhapVoVehicles.length }}</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'nhaptrave'" :class="[activeMenu === 'nhaptrave' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center justify-between px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <span class="flex items-center min-w-0">
                  <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'nhaptrave' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 10h10a8 8 0 018 8v2M3 10l6 6m-6-6l6-6" />
                  </svg>
                  <span class="truncate">Nhập hàng trả về</span>
                </span>
                <span v-if="nhapTraVeVehicles.length > 0" class="ml-2 py-0.5 px-2 rounded-full text-xs font-bold" :class="activeMenu === 'nhaptrave' ? 'bg-blue-100 text-blue-700' : 'bg-slate-100 text-slate-600'">{{ nhapTraVeVehicles.length }}</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'demkho'" :class="[activeMenu === 'demkho' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'demkho' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4" />
                </svg>
                <span class="truncate">Đếm kho</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'dieuchuyen'" :class="[activeMenu === 'dieuchuyen' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'dieuchuyen' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4" />
                </svg>
                <span class="truncate">Điều chuyển nội bộ</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'holdunhold'" :class="[activeMenu === 'holdunhold' ? 'bg-amber-50 text-amber-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'holdunhold' ? 'text-amber-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                </svg>
                <span class="truncate">Hold/ UnHold</span>
              </button>
            </li>
            <li v-if="isThuKho">
              <button @click="activeMenu = 'scanchungtu'" :class="[activeMenu === 'scanchungtu' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'scanchungtu' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
                </svg>
                <span class="truncate">Scan chứng từ</span>
              </button>
            </li>
            <li v-if="isThuKho" class="pt-4 mt-4 border-t border-slate-100">
              <button @click="activeMenu = 'baocao'" :class="[activeMenu === 'baocao' ? 'bg-blue-50 text-blue-700 font-semibold' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900', 'group flex items-center px-3 py-2.5 text-sm rounded-lg w-full text-left transition-colors']">
                <svg class="mr-3 h-5 w-5 flex-shrink-0" :class="activeMenu === 'baocao' ? 'text-blue-600' : 'text-slate-400 group-hover:text-slate-500'" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 17v-2m3 2v-4m3 4v-6m2 10H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
                <span class="truncate">Báo cáo</span>
              </button>
            </li>
          </ul>
        </nav>
        
        <div class="p-4 border-t border-slate-200 flex flex-col gap-4 mt-auto">
          <div v-if="isBaoVe" class="flex flex-col items-center bg-white px-4 py-2 rounded-xl border border-slate-200 shadow-sm w-full">
            <span class="text-xs text-slate-500 font-medium mb-1">Tỷ lệ Lấy mẫu</span>
            <div class="text-xl font-bold" :class="checkedPercentage < 5 ? 'text-red-600' : 'text-green-600'">
              {{ checkedPercentage }}% <span class="text-xs text-slate-400 font-normal">({{ checkedVehicles }}/{{ totalVehicles }})</span>
            </div>
          </div>
        </div>
      </aside>

      <!-- Main Content -->
      <div class="flex-1 flex flex-col w-full overflow-hidden">
        <!-- Mobile Navigation -->
        <div class="md:hidden flex items-center overflow-x-auto bg-white border-b border-slate-200 custom-scrollbar flex-shrink-0">
          <button @click="activeMenu = 'dashboard'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'dashboard' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">DS Xe trong sân</button>
          <button v-if="isThuKho" @click="activeMenu = 'nhaphang'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'nhaphang' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Nhập hàng</button>
          <button v-if="isThuKho" @click="activeMenu = 'xuathang'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'xuathang' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Xuất hàng</button>
          <button v-if="isThuKho" @click="activeMenu = 'nhapvo'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'nhapvo' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Nhập vỏ</button>
          <button v-if="isThuKho" @click="activeMenu = 'nhaptrave'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'nhaptrave' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Nhập hàng trả về</button>
          <button v-if="isThuKho" @click="activeMenu = 'demkho'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'demkho' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Đếm kho</button>
          <button v-if="isThuKho" @click="activeMenu = 'dieuchuyen'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'dieuchuyen' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Điều chuyển nội bộ</button>
          <button v-if="isThuKho" @click="activeMenu = 'holdunhold'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'holdunhold' ? 'text-amber-600 border-amber-600' : 'text-slate-500 border-transparent']">Hold/ UnHold</button>
          <button v-if="isThuKho" @click="activeMenu = 'scanchungtu'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'scanchungtu' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Scan chứng từ</button>
          <button v-if="isThuKho" @click="activeMenu = 'baocao'" :class="['px-4 py-3 whitespace-nowrap text-sm font-medium border-b-2 transition-colors', activeMenu === 'baocao' ? 'text-blue-600 border-blue-600' : 'text-slate-500 border-transparent']">Báo cáo</button>
          
          <div v-if="isBaoVe" class="flex-shrink-0 px-3 py-1 mx-2 border-l border-slate-200 flex flex-col items-center justify-center">
            <span class="text-[10px] text-slate-500 font-medium">Lấy mẫu</span>
            <div class="text-sm font-bold" :class="checkedPercentage < 5 ? 'text-red-600' : 'text-green-600'">
              {{ checkedPercentage }}% <span class="text-[10px] text-slate-400 font-normal">({{ checkedVehicles }}/{{ totalVehicles }})</span>
            </div>
          </div>
        </div>

        <main class="flex-1 w-full p-4 sm:p-6 lg:p-8 overflow-y-auto">
        <div v-if="activeMenu === 'dashboard'">
      
      <!-- Tabs -->
      <div class="flex overflow-x-auto border-b border-gray-200 mb-6 custom-scrollbar pb-2">
        <button v-for="(tab, index) in tabs" :key="index" @click="activeTab = index" 
          :class="[
            'px-4 py-3 sm:px-6 whitespace-nowrap font-medium text-sm transition-colors border-b-2 outline-none',
            activeTab === index ? 'border-blue-500 text-blue-600' : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
          ]">
          {{ tab.name }}
          <span class="ml-2 py-0.5 px-2 bg-gray-100 rounded-full text-xs" :class="activeTab === index ? 'bg-blue-100 text-blue-600' : ''">
            {{ filteredVehicles(index).length }}
          </span>
        </button>
      </div>

      <!-- Content -->
      <div v-if="loading" class="text-center py-10">
        <div class="animate-spin rounded-full h-10 w-10 border-b-2 border-blue-600 mx-auto"></div>
        <p class="mt-4 text-slate-500">Đang tải dữ liệu...</p>
      </div>
      
      <div v-else>
        <!-- Mobile & Tablet View: Cards -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6 lg:hidden">
          <div v-for="xe in filteredVehicles(activeTab)" :key="xe.id" class="bg-white rounded-2xl shadow-sm border border-slate-200 p-5 hover:shadow-md transition-shadow flex flex-col">
            <div class="flex justify-between items-start mb-4">
              <div>
                <h3 class="font-bold text-lg text-slate-800">{{ xe.bienSo || 'N/A' }}</h3>
                <p class="text-sm text-slate-500 mt-0.5">{{ xe.tenLaiXe }}</p>
              </div>
              <span class="px-2.5 py-1 bg-blue-50 text-blue-700 text-xs font-bold rounded-lg">{{ xe.lyDoVaoKho }}</span>
            </div>
            
            <div class="space-y-2 mb-6 flex-1">
              <div class="flex items-center justify-between text-sm">
                <span class="text-slate-500">Nhà vận tải:</span>
                <span class="font-medium text-slate-800 text-right ml-2">{{ xe.tenNhaThauVanTai }}</span>
              </div>
              <div class="flex items-center justify-between text-sm" v-if="activeTab > 0">
                <span class="text-slate-500">TG trong sân:</span>
                <span class="font-bold text-red-600">{{ computeThoiGianTrongSan(xe) }}</span>
              </div>
              <div class="flex items-start justify-between text-sm">
                <span class="text-slate-500">Chứng từ:</span>
                <div class="font-medium text-slate-800 text-right ml-2 flex flex-col gap-1">
                  <template v-if="xe.chungTus && xe.chungTus.length">
                    <span v-for="(ct, idx) in xe.chungTus" :key="idx">{{ ct }}</span>
                  </template>
                  <span v-else>-</span>
                </div>
              </div>
              <div class="flex items-center justify-between text-sm">
                <span class="text-slate-500">Pre-Checklist:</span>
                <span v-if="xe.pre_Tripchecklist_Time" class="text-green-600 font-bold">Đạt</span>
                <span v-else class="text-amber-500 font-bold">Chưa</span>
              </div>
              <div class="flex items-center justify-between text-sm">
                <span class="text-slate-500">Vệ sinh xe:</span>
                <span v-if="xe.kiemTraVeSinh_Time" class="text-green-600 font-bold">Đạt</span>
                <span v-else class="text-amber-500 font-bold">Chưa</span>
              </div>
              <div v-if="xe.lyDoHuy" class="mt-3 p-3 bg-red-50 text-red-700 text-sm rounded-lg border border-red-100 flex items-start gap-2">
                <span class="font-bold whitespace-nowrap">Đã hủy:</span>
                <span>{{ xe.lyDoHuy }}</span>
              </div>
              <div v-if="activeTab === 0 && isBaoVe" class="pt-2">
                <button @click="openAuditModal(xe)" class="w-full text-xs bg-indigo-50 text-indigo-700 font-bold py-2 rounded-lg border border-indigo-200 hover:bg-indigo-100 transition-colors">
                  <span v-if="xe.baoVeKiemTra_Time">✅ Bảo vệ đã kiểm tra</span>
                  <span v-else>🔍 Bảo vệ kiểm tra</span>
                </button>
              </div>
            </div>
            
            <!-- Actions -->
            <div v-if="showDashboardActionColumn" class="mt-auto border-t pt-4">
              <template v-if="activeTab === 0 && isBaoVe">
                <div class="flex gap-2">
                  <button @click="openRejectModal(xe)" class="flex-1 bg-red-50 hover:bg-red-100 text-red-600 font-bold py-2.5 rounded-xl border border-red-200 transition-colors">
                    Từ chối
                  </button>
                  <button @click="updateStatus(xe.id, 1)" :disabled="!xe.pre_Tripchecklist_Time || !xe.kiemTraVeSinh_Time" class="flex-[2] bg-blue-600 hover:bg-blue-700 disabled:bg-slate-300 disabled:cursor-not-allowed text-white font-bold py-2.5 rounded-xl transition-colors">
                    Đồng ý
                  </button>
                </div>
              </template>
              <template v-else-if="activeTab === 1 && isThuKho">
                <button @click="updateStatus(xe.id, 2, xe)" :class="['w-full text-white font-bold py-2.5 rounded-xl transition-colors', (xe.lyDoVaoKho || '').toLowerCase().includes('nhập') ? 'bg-emerald-600 hover:bg-emerald-700' : 'bg-orange-500 hover:bg-orange-600']">
                  {{ (xe.lyDoVaoKho || '').toLowerCase().includes('nhập') ? 'Hoàn tất Nhập hàng' : 'Hoàn tất Xuất hàng' }}
                </button>
              </template>
              <template v-else-if="activeTab === 1 && isBaoVe">
                <button v-if="!xe.baoVeKiemTraTrongKho_Time" @click="updateChangBuoc(xe.id)" class="w-full bg-indigo-600 hover:bg-indigo-700 text-white font-bold py-2.5 rounded-xl transition-colors">
                  Xác nhận chằng buộc
                </button>
                <div v-else class="w-full text-center text-green-600 font-bold py-2.5 bg-green-50 rounded-xl border border-green-200">
                  ✅ Đã chằng buộc
                </div>
              </template>
              <template v-else-if="activeTab === 2 && isBaoVe">
                <button @click="updateStatus(xe.id, 3)" class="w-full bg-green-600 hover:bg-green-700 text-white font-bold py-2.5 rounded-xl transition-colors">
                  Xác nhận ra sân
                </button>
              </template>
            </div>
          </div>
        </div>

        <!-- Desktop View: Table -->
        <div class="hidden lg:block overflow-x-auto bg-white rounded-xl shadow-sm border border-slate-200">
          <table class="w-full text-left border-collapse min-w-[800px]">
            <thead>
              <tr class="bg-slate-50 border-b border-slate-200 text-sm text-slate-600">
                <th class="p-4 font-semibold whitespace-nowrap">Biển số / Lái xe</th>
                <th class="p-4 font-semibold whitespace-nowrap">Lý do</th>
                <th class="p-4 font-semibold whitespace-nowrap">Chứng từ</th>
                <th class="p-4 font-semibold whitespace-nowrap">Nhà vận tải</th>
                <th class="p-4 font-semibold whitespace-nowrap" v-if="activeTab > 0">TG trong sân</th>
                <th class="p-4 font-semibold whitespace-nowrap">Trạng thái (Pre / VS)</th>
                <th v-if="showDashboardActionColumn" class="p-4 font-semibold text-right whitespace-nowrap">{{ activeTab === 0 ? 'Cho vào kho' : 'Thao tác' }}</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="xe in filteredVehicles(activeTab)" :key="'table-'+xe.id" class="border-b border-slate-100 hover:bg-slate-50 transition-colors">
                <td class="p-4">
                  <div class="font-bold text-slate-800 text-base">{{ xe.bienSo || 'N/A' }}</div>
                  <div class="text-sm text-slate-500">{{ xe.tenLaiXe }}</div>
                </td>
                <td class="p-4">
                  <span class="px-2.5 py-1 bg-blue-50 text-blue-700 text-xs font-bold rounded-lg">{{ xe.lyDoVaoKho }}</span>
                </td>
                <td class="p-4 text-sm text-slate-800">
                  <div v-if="xe.chungTus && xe.chungTus.length" class="flex flex-col gap-1">
                    <span v-for="(ct, idx) in xe.chungTus" :key="idx">{{ ct }}</span>
                  </div>
                  <span v-else>-</span>
                </td>
                <td class="p-4 text-sm font-medium text-slate-800">{{ xe.tenNhaThauVanTai }}</td>
                <td class="p-4 text-sm font-bold text-red-600" v-if="activeTab > 0">{{ computeThoiGianTrongSan(xe) }}</td>
                <td class="p-4 text-sm">
                  <div class="flex items-center gap-2 mb-1.5">
                    <span class="text-slate-500 w-8 text-xs font-medium">Pre:</span>
                    <span v-if="xe.pre_Tripchecklist_Time" class="text-green-600 font-bold text-xs bg-green-50 px-2 py-0.5 rounded border border-green-100">Đạt</span>
                    <span v-else class="text-amber-500 font-bold text-xs bg-amber-50 px-2 py-0.5 rounded border border-amber-100">Chưa</span>
                  </div>
                  <div class="flex items-center gap-2 mb-2">
                    <span class="text-slate-500 w-8 text-xs font-medium">VS:</span>
                    <span v-if="xe.kiemTraVeSinh_Time" class="text-green-600 font-bold text-xs bg-green-50 px-2 py-0.5 rounded border border-green-100">Đạt</span>
                    <span v-else class="text-amber-500 font-bold text-xs bg-amber-50 px-2 py-0.5 rounded border border-amber-100">Chưa</span>
                  </div>
                  <div v-if="xe.lyDoHuy" class="mb-2 text-[11px] bg-red-50 text-red-600 px-2 py-1 rounded border border-red-100 font-medium whitespace-normal max-w-[150px]">
                    <span class="font-bold">Đã hủy:</span> {{ xe.lyDoHuy }}
                  </div>
                  <div v-if="activeTab === 0 && isBaoVe">
                    <button @click="openAuditModal(xe)" class="text-[11px] bg-indigo-50 text-indigo-700 font-bold px-2 py-1 rounded border border-indigo-200 hover:bg-indigo-100 transition-colors w-full text-center">
                      <span v-if="xe.baoVeKiemTra_Time">✅ Bảo vệ đã kiểm tra</span>
                      <span v-else>🔍 Bảo vệ kiểm tra</span>
                    </button>
                  </div>
                </td>
                <td v-if="showDashboardActionColumn" class="p-4 text-right">
                  <template v-if="activeTab === 0 && isBaoVe">
                    <div class="flex justify-end gap-2">
                      <button @click="openRejectModal(xe)" class="inline-block bg-red-50 hover:bg-red-100 text-red-600 border border-red-200 text-sm font-bold px-4 py-2 rounded-lg transition-colors shadow-sm">
                        Từ chối
                      </button>
                      <button @click="updateStatus(xe.id, 1)" :disabled="!xe.pre_Tripchecklist_Time || !xe.kiemTraVeSinh_Time" class="inline-block bg-blue-600 hover:bg-blue-700 disabled:bg-slate-300 disabled:cursor-not-allowed text-white text-sm font-bold px-5 py-2 rounded-lg transition-colors shadow-sm">
                        Đồng ý
                      </button>
                    </div>
                  </template>
                  <template v-else-if="activeTab === 1 && isThuKho">
                    <button @click="updateStatus(xe.id, 2, xe)" :class="['inline-block text-white text-sm font-bold px-5 py-2 rounded-lg transition-colors shadow-sm', (xe.lyDoVaoKho || '').toLowerCase().includes('nhập') ? 'bg-emerald-600 hover:bg-emerald-700' : 'bg-orange-500 hover:bg-orange-600']">
                      {{ (xe.lyDoVaoKho || '').toLowerCase().includes('nhập') ? 'Hoàn tất Nhập hàng' : 'Hoàn tất Xuất hàng' }}
                    </button>
                  </template>
                  <template v-else-if="activeTab === 1 && isBaoVe">
                    <button v-if="!xe.baoVeKiemTraTrongKho_Time" @click="updateChangBuoc(xe.id)" class="inline-block bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-bold px-5 py-2 rounded-lg transition-colors shadow-sm">
                      Xác nhận chằng buộc
                    </button>
                    <span v-else class="inline-block text-green-600 font-bold px-3 py-2 bg-green-50 rounded-lg border border-green-200 text-sm">
                      ✅ Đã chằng buộc
                    </span>
                  </template>
                  <template v-else-if="activeTab === 2 && isBaoVe">
                    <button @click="updateStatus(xe.id, 3)" class="inline-block bg-green-600 hover:bg-green-700 text-white text-sm font-bold px-5 py-2 rounded-lg transition-colors shadow-sm">
                      Xác nhận ra sân
                    </button>
                  </template>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        
        <!-- Empty State -->
        <div v-if="filteredVehicles(activeTab).length === 0" class="py-16 text-center text-slate-500 bg-white rounded-xl border border-slate-200 mt-6 lg:mt-0 lg:border-t-0 lg:rounded-t-none">
          <svg class="w-16 h-16 mx-auto text-slate-300 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 13V6a2 2 0 00-2-2H6a2 2 0 00-2 2v7m16 0v5a2 2 0 01-2 2H6a2 2 0 01-2-2v-5m16 0h-2.586a1 1 0 00-.707.293l-2.414 2.414a1 1 0 01-.707.293h-3.172a1 1 0 01-.707-.293l-2.414-2.414A1 1 0 006.586 13H4"></path></svg>
          <p>Không có xe nào ở trạng thái này.</p>
        </div>
        </div> <!-- Close v-else -->
        </div> <!-- Close activeMenu === dashboard -->

        <!-- Các menu Nhập hàng / Xuất hàng / Nhập vỏ / Nhập hàng trả về -->
        <div v-else-if="currentTicketMenu" class="bg-white rounded-xl shadow-sm border border-slate-200 h-full flex flex-col">
          <div class="p-6 border-b border-slate-100 flex flex-wrap justify-between items-center gap-3">
            <h2 class="text-xl font-bold text-slate-800">{{ currentTicketMenu.title }}</h2>
            <div class="flex items-center gap-2 text-xs sm:text-sm">
              <span :class="['px-3 py-1.5 rounded-full font-semibold border', currentTicketMenu.theme.headerBadge]">
                Tổng phiếu tồn đọng: <span class="font-bold">{{ currentTicketMenu.vehicles.length }}</span>
              </span>
            </div>
          </div>
          
          <!-- 2 tabs riêng cho đúng loại nghiệp vụ -->
          <div class="px-6 pt-2 border-b border-slate-100 flex overflow-x-auto custom-scrollbar gap-6 bg-slate-50/50">
            <button 
              v-for="(tab, index) in currentTicketMenu.tabs" 
              :key="tab.key"
              @click="setTicketMenuTab(currentTicketMenu.menuKey, index)"
              class="pb-3 pt-1 whitespace-nowrap text-sm font-semibold transition-all relative border-b-2 flex items-center"
              :class="currentTicketMenu.activeTab === index ? currentTicketMenu.theme.tabActive : 'text-slate-500 border-transparent hover:text-slate-700'"
            >
              <span>{{ tab.name }}</span>
              <span class="ml-2 py-0.5 px-2 rounded-full text-xs font-bold" :class="currentTicketMenu.activeTab === index ? currentTicketMenu.theme.tabCountActive : 'bg-slate-200/80 text-slate-600'">
                {{ tab.vehicles.length }}
              </span>
            </button>
          </div>
          
          <div class="p-4 sm:p-6 overflow-auto flex-1 bg-slate-50">
            <div v-if="currentTicketMenu.activeVehicles.length === 0" class="text-center py-12 text-slate-500 bg-white rounded-xl border border-slate-200">
              <svg class="w-16 h-16 mx-auto text-slate-300 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 13V6a2 2 0 00-2-2H6a2 2 0 00-2 2v7m16 0v5a2 2 0 01-2 2H6a2 2 0 01-2-2v-5m16 0h-2.586a1 1 0 00-.707.293l-2.414 2.414a1 1 0 01-.707.293h-3.172a1 1 0 01-.707-.293l-2.414-2.414A1 1 0 006.586 13H4"></path></svg>
              <p>Không có dữ liệu.</p>
            </div>
            
            <div v-else class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              <div
                v-for="xe in currentTicketMenu.activeVehicles"
                :key="xe.id"
                @click="handleTicketMenuCardClick(xe, currentTicketMenu.menuKey)"
                :class="['bg-white rounded-2xl shadow-sm border p-5 hover:shadow-md transition-shadow relative overflow-hidden cursor-pointer flex flex-col', currentTicketMenu.theme.cardBorder]"
              >
                <div :class="['absolute top-0 right-0 w-16 h-16 rounded-bl-full -z-0', currentTicketMenu.theme.cardCorner]"></div>
                <div class="relative z-10 flex-1 flex flex-col">
                  <div class="flex justify-between items-start mb-4">
                    <div>
                      <h3 class="font-bold text-lg text-slate-800">{{ xe.bienSo || 'N/A' }}</h3>
                      <p class="text-sm text-slate-500 font-medium">{{ xe.tenLaiXe }}</p>
                    </div>
                    <span :class="['px-2.5 py-1 text-xs font-bold rounded-lg', currentTicketMenu.theme.timeBadge]">{{ computeThoiGianTrongSan(xe) }}</span>
                  </div>
                  
                  <div class="space-y-3 pt-3 border-t border-slate-100 flex-1">
                    <div class="flex flex-col">
                      <span class="text-xs text-slate-500 font-medium uppercase tracking-wider mb-2">Chứng từ</span>
                      <div class="text-sm font-semibold text-slate-800 break-words flex flex-col gap-3">
                        <template v-if="Object.keys(getChungTusForMenu(xe.chungTus, currentTicketMenu.ticketType)).length">
                          <div v-for="(docs, type) in getChungTusForMenu(xe.chungTus, currentTicketMenu.ticketType)" :key="type" class="space-y-1.5">
                            <span class="text-[10px] font-bold text-slate-500 uppercase tracking-wide block mb-1">{{ type }}</span>
                            <div v-for="(groupDocs, label) in groupDocsByLabel(xe, docs)" :key="label" :class="['flex items-center gap-2 p-1.5 border rounded-md', currentTicketMenu.theme.docBox]">
                              <span v-if="label !== 'Khác'" :class="['text-[9px] uppercase font-bold px-1.5 py-0.5 rounded border leading-none flex-shrink-0', currentTicketMenu.theme.docLabel]">{{ label }}</span>
                              <span :class="['font-semibold text-xs', currentTicketMenu.theme.docText]">{{ groupDocs.join('; ') }}</span>
                            </div>
                          </div>
                        </template>
                        <span v-else class="text-slate-400 italic font-normal">-</span>
                      </div>
                    </div>
                  </div>

                  <div v-if="currentTicketMenu.activeTab === 1" :class="['mt-4 pt-3 border-t border-slate-100 flex items-center justify-end gap-1.5 text-xs font-semibold', currentTicketMenu.theme.printHint]">
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z"></path></svg>
                    <span>Nhấn để xem &amp; in phiếu</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div v-else-if="activeMenu === 'demkho'" class="bg-white rounded-xl shadow-sm border border-slate-200 p-8 h-full flex flex-col">
          <div class="flex justify-between items-center mb-6">
            <h2 class="text-xl font-bold text-slate-800">Đếm kho: {{ khohangInfo?.name }}</h2>
            <div class="flex bg-slate-100 p-1 rounded-lg">
              <button @click="activeDemKhoTab = 'sodo'" :class="['px-4 py-1.5 rounded-md text-sm font-medium transition-colors', activeDemKhoTab === 'sodo' ? 'bg-white shadow-sm text-blue-600' : 'text-slate-600 hover:text-slate-900']">Sơ đồ kho</button>
              <button @click="activeDemKhoTab = 'sodem'" :class="['px-4 py-1.5 rounded-md text-sm font-medium transition-colors', activeDemKhoTab === 'sodem' ? 'bg-white shadow-sm text-blue-600' : 'text-slate-600 hover:text-slate-900']">Số đếm</button>
            </div>
            <div class="flex items-center gap-2">
              <template v-if="activeDemKhoTab === 'sodo'">
                <div class="relative">
                  <input :value="demKhoViTriSearchQuery"
                         @input="onDemKhoViTriInput"
                         @focus="onDemKhoViTriFocus"
                         @blur="handleDemKhoViTriBlur"
                         @keydown.down.prevent="onDemKhoViTriArrowDown"
                         @keydown.up.prevent="onDemKhoViTriArrowUp"
                         @keydown.enter="onDemKhoViTriEnter"
                         type="text" placeholder="Tìm vị trí..." class="px-3 py-1.5 border border-slate-300 rounded-lg text-sm w-48 focus:ring-2 focus:ring-blue-500 focus:outline-none uppercase font-medium">
                  
                  <!-- Dropdown Vị trí Đếm kho -->
                  <div v-if="showDemKhoViTriDropdown && filteredDemKhoViTri.length > 0" ref="demKhoViTriDropdownList" class="absolute z-50 w-full left-0 mt-1 bg-white border border-slate-200 rounded-lg shadow-lg max-h-60 overflow-y-auto custom-scrollbar">
                    <ul class="py-1 text-sm text-slate-700">
                      <li v-for="(vt, index) in filteredDemKhoViTri" :key="vt.maLocal" @mousedown.prevent="selectDemKhoViTri(vt.maLocal)" :class="['px-4 py-2 cursor-pointer flex justify-between items-center transition-colors', selectedDemKhoViTriIndex === index ? 'bg-blue-100' : 'hover:bg-blue-50']">
                        <span class="font-bold text-blue-700">{{ vt.maLocal }}</span>
                      </li>
                    </ul>
                  </div>
                </div>
                <button @click="onDemKhoManualGo" class="bg-blue-600 hover:bg-blue-700 text-white px-4 py-1.5 rounded-lg text-sm font-bold shadow-sm transition-colors">Go</button>
                <input
                  v-model="demKhoProductFilter"
                  type="text"
                  placeholder="Lọc mã SP (tô xanh)..."
                  class="px-3 py-1.5 border border-emerald-300 rounded-lg text-sm w-44 focus:ring-2 focus:ring-emerald-500 focus:outline-none uppercase font-medium bg-emerald-50/40"
                  title="Nhập mã sản phẩm để tô xanh các vị trí có cùng mã sản phẩm và tính sức chứa còn lại theo Block Stacking"
                >
                <button @click="fetchLayout" class="text-sm bg-blue-50 text-blue-600 px-3 py-1.5 rounded-lg hover:bg-blue-100 font-semibold transition-colors">
                  Làm mới sơ đồ
                </button>
              </template>
            </div>
          </div>
          
          <div v-if="activeDemKhoTab === 'sodo'"
            ref="layoutContainer"
            class="flex-1 bg-slate-200 rounded-2xl shadow-inner border border-slate-300 relative overflow-auto"
            :class="isDraggingLayout ? 'cursor-grabbing' : 'cursor-grab'"
            @mousedown="onLayoutMouseDown"
            @mousemove="onLayoutMouseMove"
            @mouseup="onLayoutMouseUp"
            @mouseleave="onLayoutMouseLeave"
          >
            <div v-if="loadingLayout" class="absolute inset-0 flex items-center justify-center bg-white/50 z-50">
              <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
            </div>
            
            <div v-else-if="layoutItems.length === 0" class="absolute inset-0 flex items-center justify-center text-slate-400 font-medium">
              Chưa có sơ đồ Layout nào được thiết lập cho kho này
            </div>
            
            <div v-else class="relative w-[3000px] h-[3000px] bg-[url('data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAiIGhlaWdodD0iMjAiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+PGNpcmNsZSBjeD0iMiIgY3k9IjIiIHI9IjEiIGZpbGw9IiNjYmQ1ZTEiLz48L3N2Zz4=')]">
              <!-- Layout Items Read-Only -->
              <div 
                v-for="item in layoutItems" 
                :key="item.id"
                @dblclick="onDemKhoLayoutElementDblClick(item)"
                @mouseenter="onHoverDemKhoLayoutItem(item)"
                @mouseleave="hoveredDemKhoLayoutItem = null"
                :class="[
                  'absolute flex items-center justify-center select-none transition-shadow group',
                  (item.elementType === 'line' || item.maLocal.startsWith('LINE_')) ? 'bg-slate-800 shadow-sm border-0' : 
                  item.elementType === 'text' ? `bg-transparent text-slate-800 shadow-none border-0 ring-0 outline-none leading-none ${item.hang === 'bold' ? 'font-bold' : 'font-normal'}` : 
                  getLayoutLocationStats(item, activeDemKhoFilterProduct).hasSameProduct
                    ? 'bg-emerald-100 border-2 border-emerald-500 shadow-md rounded hover:shadow-lg cursor-pointer'
                    : 'bg-white border-2 border-blue-500 shadow-md rounded hover:shadow-lg cursor-pointer'
                ]"
                :style="{ 
                  left: item.positionX + 'px', 
                  top: item.positionY + 'px',
                  width: item.width + 'px',
                  height: item.height + 'px',
                  borderRadius: (item.borderRadius || 0) + 'px',
                  transform: `rotate(${item.rotation || 0}deg)`,
                  transformOrigin: (item.elementType === 'line' || item.maLocal.startsWith('LINE_')) ? '0% 50%' : '50% 50%',
                  fontSize: item.elementType === 'text' ? (item.height * 0.6) + 'px' : undefined,
                  zIndex: 1
                }"
              >
                <!-- Content -->
                <div class="text-center w-full px-1.5 overflow-hidden" v-if="(!item.elementType && !item.maLocal.startsWith('LINE_')) || item.elementType === 'local'">
                  <div class="font-bold truncate leading-tight" :class="getLayoutLocationStats(item, activeDemKhoFilterProduct).hasSameProduct ? 'text-emerald-900' : 'text-slate-800'" :title="item.maLocal">{{ item.maLocal }}</div>
                  <div
                    v-if="getLayoutLocationStats(item, activeDemKhoFilterProduct).isConfigured"
                    class="text-[10px] font-bold truncate leading-tight mt-0.5"
                    :class="getLayoutLocationStats(item, activeDemKhoFilterProduct).remaining <= 0 ? 'text-red-600' : (getLayoutLocationStats(item, activeDemKhoFilterProduct).hasSameProduct ? 'text-emerald-700' : 'text-indigo-700')"
                  >
                    {{ getLayoutLocationStats(item, activeDemKhoFilterProduct).capacity }}/{{ getLayoutLocationStats(item, activeDemKhoFilterProduct).used }}/{{ getLayoutLocationStats(item, activeDemKhoFilterProduct).remaining }}
                  </div>
                  <div v-else-if="getLayoutLocationStats(item, activeDemKhoFilterProduct).used > 0" class="text-[10px] font-semibold text-amber-700 truncate leading-tight mt-0.5">
                    SD: {{ getLayoutLocationStats(item, activeDemKhoFilterProduct).used }} PL
                  </div>
                  <div class="text-[10px] text-slate-500 truncate leading-tight" v-else-if="item.hang || item.cot">H:{{item.hang}} - C:{{item.cot}}</div>
                </div>
                <div class="w-full h-full flex items-center justify-center overflow-hidden" v-else-if="item.elementType === 'text'">
                  {{ item.maLocal }}
                </div>
              </div>

              <!-- Tooltip thẳng (không xoay theo hình) cho Đếm kho Sơ đồ -->
              <div
                v-if="hoveredDemKhoLayoutItem"
                class="absolute w-60 bg-gray-900 text-white text-xs rounded-lg py-2 px-2.5 pointer-events-none z-50 shadow-xl text-left"
                :style="getFloatingTooltipStyle(hoveredDemKhoLayoutItem)"
              >
                <p class="font-bold text-center text-sm">{{ hoveredDemKhoLayoutItem.maLocal }}</p>
                <p v-if="hoveredDemKhoLayoutItem.hang || hoveredDemKhoLayoutItem.cot" class="text-center text-[11px] text-slate-300">Dãy: {{ hoveredDemKhoLayoutItem.hang || '-' }} | STT: {{ hoveredDemKhoLayoutItem.cot || '-' }}</p>
                <div class="mt-1.5 pt-1.5 border-t border-gray-700 space-y-0.5 text-[11px]">
                  <p v-if="hoveredDemKhoLayoutItem.palletWidth > 0 && hoveredDemKhoLayoutItem.palletLength > 0" class="text-indigo-300">
                    Kích thước: R{{ hoveredDemKhoLayoutItem.palletWidth }} × D{{ hoveredDemKhoLayoutItem.palletLength }} (Cao: {{ getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).blockStacking }} tầng)
                  </p>
                  <p>Sức chứa pallet: <b class="text-white">{{ getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).isConfigured ? getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).capacity + ' PL' : 'Chưa cấu hình' }}</b></p>
                  <p>Sử dụng hiện tại: <b class="text-amber-300">{{ getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).used }} PL</b></p>
                  <p v-if="getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).isConfigured">
                    Sức chứa còn lại: <b :class="getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).remaining > 0 ? 'text-emerald-400' : 'text-red-400'">{{ getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).remaining }} PL</b>
                  </p>
                </div>
                <div v-if="getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).stockItems.length > 0" class="mt-1.5 pt-1.5 border-t border-gray-700 text-[10px] text-slate-300 space-y-0.5">
                  <div class="font-semibold text-slate-200">Hàng đang có:</div>
                  <div v-for="(st, sIdx) in getLayoutLocationStats(hoveredDemKhoLayoutItem, activeDemKhoFilterProduct).stockItems.slice(0, 4)" :key="sIdx" class="truncate">
                    • {{ st.maHang }}: {{ st.chan }} chẵn{{ st.le > 0 ? ' / ' + st.le + ' lẻ' : '' }}
                  </div>
                </div>
                <p v-if="hoveredDemKhoLayoutItem.ghiChu" class="mt-1 border-t border-gray-700 pt-1 text-[11px] text-slate-300">{{ hoveredDemKhoLayoutItem.ghiChu }}</p>
              </div>
            </div>
          </div>

          <!-- Tab Số đếm (Bảng tạm) -->
          <div v-else class="flex-1 bg-white border border-slate-200 rounded-lg overflow-hidden flex flex-col">
            <div class="flex-1 overflow-auto flex flex-col">
              <div v-if="currentCountSession.length === 0" class="p-8 text-center text-slate-500 flex-1 flex items-center justify-center">
                Chưa có vị trí nào được đếm trong phiên này. Hãy sang tab Sơ đồ kho và đúp chuột vào một vị trí để đếm.
              </div>
              <div v-else class="overflow-auto flex-1 p-2">
                <table class="w-full text-sm border-collapse border border-slate-200">
                  <thead class="bg-slate-100 border-b border-slate-300 text-xs text-slate-600 uppercase sticky top-0 z-10 shadow-sm">
                    <tr>
                      <th class="px-4 py-3 text-left font-semibold border-r border-slate-200">Sản phẩm</th>
                      <th class="px-4 py-3 text-center font-semibold border-r border-slate-200">NSX / HSD</th>
                      <th class="px-4 py-3 text-center font-semibold border-r border-slate-200 w-32">Số Đếm<br>(Chẵn / Lẻ)</th>
                      <th class="px-4 py-3 text-center font-semibold border-r border-slate-200 w-32">Chênh lệch<br>(Chẵn / Lẻ)</th>
                      <th class="px-4 py-3 text-left font-semibold">Ghi chú</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-slate-200">
                    <template v-for="(phieu, idx) in currentCountSession" :key="phieu.id">
                      <!-- Dòng Vị Trí -->
                      <tr class="bg-blue-50/80 border-t-2 border-slate-300">
                        <td colspan="5" class="px-4 py-2">
                          <div class="flex justify-between items-center">
                            <div class="flex items-center gap-2">
                              <span class="text-blue-800 font-bold text-base">Vị trí: {{ phieu.viTri }}</span>
                              <span class="text-slate-500 text-xs font-medium bg-white px-2 py-0.5 rounded-full border border-blue-100">{{ phieu.chiTiets.length }} mã hàng</span>
                              <span v-if="phieu.ghiChu" class="text-slate-600 text-xs italic ml-2">- {{ phieu.ghiChu }}</span>
                            </div>
                            <button @click="viewPhieuDemKho(phieu)" class="text-blue-600 hover:text-blue-800 text-xs font-bold bg-white px-3 py-1 rounded shadow-sm border border-blue-200 hover:bg-blue-50 transition-colors">Sửa vị trí này</button>
                          </div>
                        </td>
                      </tr>
                      <!-- Các dòng Chi Tiết -->
                      <tr v-for="(ct, cIdx) in phieu.chiTiets" :key="cIdx" class="hover:bg-slate-50">
                        <td class="px-4 py-2 border-r border-slate-100">
                          <div class="font-bold text-slate-800">{{ ct.maSanPham }}</div>
                          <div class="text-slate-600 text-xs">{{ ct.tenSanPham }}</div>
                        </td>
                        <td class="px-4 py-2 text-center text-slate-600 border-r border-slate-100 text-xs">
                          <div v-if="ct.ngaySanXuat">{{ formatDate(ct.ngaySanXuat) }}</div>
                          <div v-if="ct.hanSuDung">{{ formatDate(ct.hanSuDung) }}</div>
                        </td>
                        <td class="px-4 py-2 text-center border-r border-slate-100">
                          <span class="text-blue-700 font-bold">{{ ct.soDemChan }}</span>
                          <span class="text-slate-400 mx-1">/</span>
                          <span class="text-blue-600 font-medium">{{ ct.soDemLe }}</span>
                        </td>
                        <td class="px-4 py-2 text-center border-r border-slate-100">
                          <span :class="getChenhLechColor(ct.chenhLechChan)">{{ ct.chenhLechChan }}</span>
                          <span class="text-slate-400 mx-1">/</span>
                          <span :class="getChenhLechColor(ct.chenhLechLe)">{{ ct.chenhLechLe }}</span>
                        </td>
                        <td class="px-4 py-2 text-slate-600 text-xs italic">{{ ct.ghiChu }}</td>
                      </tr>
                    </template>
                  </tbody>
                </table>
              </div>
            </div>
            
            <div class="p-4 border-t border-slate-200 bg-slate-50 flex flex-wrap justify-between gap-3">
              <div class="flex gap-2">
                <button @click="startNewCountSession" class="px-4 py-2.5 bg-red-50 border border-red-200 text-red-600 hover:bg-red-100 rounded-lg font-bold transition-colors shadow-sm flex items-center gap-2">
                  Bắt đầu đếm kho (Xóa bản tạm)
                </button>
                <button @click="fetchDemKhoTam" class="px-4 py-2.5 bg-slate-200 hover:bg-slate-300 text-slate-700 rounded-lg font-medium transition-colors shadow-sm flex items-center gap-2">
                  Tải lại
                </button>
              </div>
              <div class="flex gap-2" v-if="currentCountSession.length > 0">
                <button @click="exportDemKhoExcel" class="px-6 py-2.5 bg-white border border-emerald-500 text-emerald-600 hover:bg-emerald-50 rounded-lg font-bold transition-colors shadow-sm flex items-center gap-2">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
                  Xuất Excel
                </button>
                <button @click="submitCountSession" :disabled="isSubmittingDemKho" class="px-8 py-2.5 bg-emerald-600 hover:bg-emerald-700 text-white rounded-lg font-bold transition-colors disabled:opacity-50 shadow-sm flex items-center gap-2">
                  <span v-if="isSubmittingDemKho" class="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full"></span>
                  Hoàn thành phiên đếm kho
                </button>
              </div>
            </div>
          </div>
        </div>

        <div v-else-if="activeMenu === 'dieuchuyen'" class="bg-white rounded-xl shadow-sm border border-slate-200 p-6 text-slate-500 h-full flex flex-col text-left">
          <div class="flex items-center justify-between mb-6">
            <h2 class="text-2xl font-bold text-slate-800">Điều chuyển nội bộ</h2>
            <div class="flex gap-2">
              <button @click="activeDieuChuyenTab = 'taolenh'" :class="['px-4 py-2 rounded-lg font-medium text-sm transition-colors', activeDieuChuyenTab === 'taolenh' ? 'bg-blue-100 text-blue-700' : 'bg-slate-100 text-slate-600 hover:bg-slate-200']">Tạo lệnh</button>
              <button @click="activeDieuChuyenTab = 'dangdieuchuyen'; fetchPendingLenhDcnb()" :class="['px-4 py-2 rounded-lg font-medium text-sm transition-colors', activeDieuChuyenTab === 'dangdieuchuyen' ? 'bg-blue-100 text-blue-700' : 'bg-slate-100 text-slate-600 hover:bg-slate-200']">Đang điều chuyển</button>
            </div>
          </div>

          <div v-if="activeDieuChuyenTab === 'taolenh'" class="flex-1 overflow-y-auto">
            <!-- Chọn Vị trí đi -->
            <div class="bg-white p-5 rounded-xl border border-slate-200 shadow-sm mb-6">
              <div class="flex flex-col sm:flex-row sm:items-end gap-3 mb-4">
                <div class="flex-1">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Vị trí chuyển đi</label>
                  <div class="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-slate-50 font-bold text-slate-900 min-h-[46px] flex items-center justify-between">
                    <span :class="dcnbViTriDiInput ? 'text-blue-700 text-base' : 'text-slate-400 font-normal text-sm'">
                      {{ dcnbViTriDiInput || 'Chưa chọn vị trí (chọn từ Danh sách hoặc Sơ đồ)' }}
                    </span>
                    <button v-if="dcnbViTriDiInput" type="button" @click="dcnbViTriDiInput = ''; dcnbViTriDi = ''; dcnbTonKhoList = []" class="text-slate-400 hover:text-red-500 p-1" title="Xóa chọn">
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
                    </button>
                  </div>
                </div>
                <div class="flex gap-2">
                  <button @click="openLocationListModalFor('dcnb_di')" :disabled="dcnbLoadingTonKho" class="px-5 py-2.5 bg-emerald-100 hover:bg-emerald-200 text-emerald-800 font-bold rounded-lg shadow-sm disabled:opacity-50 transition-colors flex items-center justify-center gap-2 h-[46px]">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 10h16M4 14h16M4 18h16"></path></svg>
                    Danh sách
                  </button>
                  <button @click="openLayoutModalFor('dcnb_di')" :disabled="dcnbLoadingTonKho" class="px-5 py-2.5 bg-blue-100 hover:bg-blue-200 text-blue-700 font-bold rounded-lg shadow-sm disabled:opacity-50 transition-colors flex items-center justify-center gap-2 h-[46px]">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7"></path></svg>
                    Sơ đồ kho
                  </button>
                </div>
              </div>

              <!-- Bảng tồn kho vị trí đi -->
              <div v-if="dcnbTonKhoList.length > 0" class="border border-slate-200 rounded-lg overflow-hidden mt-4">
                <div class="overflow-x-auto">
                  <table class="w-full whitespace-nowrap">
                    <thead class="bg-slate-50">
                      <tr>
                        <th class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Mã Hàng</th>
                        <th class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Tên Sản Phẩm</th>
                        <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">NSX</th>
                        <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">HSD</th>
                        <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">Tồn Chẵn</th>
                        <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">Tồn Lẻ</th>
                        <th class="px-4 py-3 text-center text-xs font-semibold text-blue-600 uppercase">Chuyển Chẵn</th>
                        <th class="px-4 py-3 text-center text-xs font-semibold text-blue-600 uppercase">Chuyển Lẻ</th>
                      </tr>
                    </thead>
                    <tbody class="divide-y divide-slate-200 bg-white">
                      <tr v-for="tk in dcnbTonKhoList" :key="tk.id" class="hover:bg-slate-50">
                        <td class="px-4 py-3 text-sm font-medium text-slate-900">{{ tk.maHang }}</td>
                        <td class="px-4 py-3 text-sm text-slate-700">{{ tk.tenSanPham }}</td>
                        <td class="px-4 py-3 text-sm text-center text-slate-600">{{ tk.ngaySanXuat ? new Date(tk.ngaySanXuat).toLocaleDateString('vi-VN') : '' }}</td>
                        <td class="px-4 py-3 text-sm text-center text-slate-600">{{ tk.hanSuDung ? new Date(tk.hanSuDung).toLocaleDateString('vi-VN') : '' }}</td>
                        <td class="px-4 py-3 text-sm text-center font-medium">{{ tk.soLuongPalletChan }}</td>
                        <td class="px-4 py-3 text-sm text-center font-medium">{{ tk.soThungLe }}</td>
                        <td class="px-4 py-3">
                          <input v-model.number="tk.xuatChan" type="number" min="0" :max="tk.soLuongPalletChan" class="w-20 px-2 py-1.5 text-sm text-center border border-blue-300 rounded focus:ring-1 focus:ring-blue-500" />
                        </td>
                        <td class="px-4 py-3">
                          <input v-model.number="tk.xuatLe" type="number" min="0" :max="tk.soThungLe" class="w-20 px-2 py-1.5 text-sm text-center border border-blue-300 rounded focus:ring-1 focus:ring-blue-500" />
                        </td>
                      </tr>
                    </tbody>
                  </table>
                </div>
                <div class="p-4 bg-slate-50 border-t border-slate-200 flex justify-end">
                  <button @click="addDcnbToDraft" class="px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white font-medium rounded-lg shadow-sm">
                    Thêm vào lệnh chuyển
                  </button>
                </div>
              </div>
              <div v-else-if="dcnbViTriDi && !dcnbLoadingTonKho" class="text-center py-6 text-slate-500 bg-slate-50 rounded-lg mt-4 border border-dashed border-slate-300">
                Không có hàng hoá tại vị trí này
              </div>
            </div>

            <!-- Vị trí đến & Danh sách lệnh -->
            <div class="bg-white p-5 rounded-xl border border-slate-200 shadow-sm">
              <div class="flex flex-col sm:flex-row sm:items-end gap-3 mb-6">
                <div class="flex-1">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Vị trí chuyển đến (Đích)</label>
                  <div class="w-full px-4 py-2.5 rounded-lg border border-slate-300 bg-slate-50 font-bold text-slate-900 min-h-[46px] flex items-center justify-between">
                    <span :class="dcnbViTriDenInput ? 'text-blue-700 text-base' : 'text-slate-400 font-normal text-sm'">
                      {{ dcnbViTriDenInput || 'Chưa chọn vị trí (chọn từ Danh sách hoặc Sơ đồ)' }}
                    </span>
                    <button v-if="dcnbViTriDenInput" type="button" @click="dcnbViTriDenInput = ''" class="text-slate-400 hover:text-red-500 p-1" title="Xóa chọn">
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
                    </button>
                  </div>
                </div>
                <div class="flex gap-2">
                  <button @click="openLocationListModalFor('dcnb_den')" class="px-5 py-2.5 bg-emerald-100 hover:bg-emerald-200 text-emerald-800 font-bold rounded-lg shadow-sm transition-colors flex items-center justify-center gap-2 h-[46px]">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 10h16M4 14h16M4 18h16"></path></svg>
                    Danh sách
                  </button>
                  <button @click="openLayoutModalFor('dcnb_den')" class="px-5 py-2.5 bg-blue-100 hover:bg-blue-200 text-blue-700 font-bold rounded-lg shadow-sm transition-colors flex items-center justify-center gap-2 h-[46px]">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7"></path></svg>
                    Sơ đồ kho
                  </button>
                </div>
              </div>

              <h3 class="text-lg font-bold text-slate-800 mb-4">Chi tiết lệnh điều chuyển trong kho</h3>

              <div class="border border-slate-200 rounded-lg overflow-hidden mb-6">
                <table class="w-full whitespace-nowrap">
                  <thead class="bg-slate-50">
                    <tr>
                      <th class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Mã SP</th>
                      <th class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase">Tên SP</th>
                      <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">NSX</th>
                      <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">HSD</th>
                      <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">Vị trí đi</th>
                      <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">Chuyển Chẵn</th>
                      <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">Chuyển Lẻ</th>
                      <th class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase">Thao tác</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-slate-100 bg-white">
                    <tr v-for="(item, index) in dcnbDraftItems" :key="index">
                      <td class="px-4 py-3 text-sm font-medium">{{ item.maSanPham }}</td>
                      <td class="px-4 py-3 text-sm truncate max-w-[200px]" :title="item.tenSanPham">{{ item.tenSanPham }}</td>
                      <td class="px-4 py-3 text-sm text-center text-slate-600">{{ formatDate(item.ngaySanXuat) }}</td>
                      <td class="px-4 py-3 text-sm text-center text-slate-600">{{ formatDate(item.hanSuDung) }}</td>
                      <td class="px-4 py-3 text-sm text-center font-bold text-slate-700">{{ item.viTriDi }}</td>
                      <td class="px-4 py-3 text-sm text-center text-blue-600 font-semibold">{{ item.soLuongChan }}</td>
                      <td class="px-4 py-3 text-sm text-center text-blue-600 font-semibold">{{ item.soLuongLe }}</td>
                      <td class="px-4 py-3 text-center">
                        <button @click="removeDcnbDraftItem(index)" class="text-red-500 hover:text-red-700">
                          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                        </button>
                      </td>
                    </tr>
                    <tr v-if="dcnbDraftItems.length === 0">
                      <td colspan="8" class="px-4 py-8 text-center text-slate-500 italic">Chưa có hàng hoá nào được thêm vào lệnh</td>
                    </tr>
                  </tbody>
                </table>
              </div>
              
              <div class="flex justify-end">
                <button @click="createLenhDcnb" :disabled="dcnbDraftItems.length === 0 || isCreatingLenh" class="px-8 py-3 bg-emerald-600 hover:bg-emerald-700 text-white font-bold rounded-lg shadow-md disabled:opacity-50 transition-colors text-lg flex items-center gap-2">
                  Tạo lệnh chuyển
                  <svg v-if="isCreatingLenh" class="animate-spin h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24"><circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle><path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path></svg>
                </button>
              </div>
            </div>
          </div>
          
          <!-- Tab Đang điều chuyển -->
          <div v-else-if="activeDieuChuyenTab === 'dangdieuchuyen'" class="flex-1 overflow-y-auto">
            <div class="bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden">
              <div v-if="loadingPendingLenhDCNB" class="p-8 text-center">
                <div class="inline-block animate-spin rounded-full h-8 w-8 border-4 border-slate-200 border-t-blue-600"></div>
                <p class="mt-2 text-slate-500">Đang tải...</p>
              </div>
              <div v-else-if="pendingLenhDCNBList.length === 0" class="p-12 text-center">
                <div class="w-16 h-16 bg-slate-50 text-slate-300 rounded-full flex items-center justify-center mx-auto mb-4">
                  <svg class="w-8 h-8" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2"></path></svg>
                </div>
                <h3 class="text-lg font-medium text-slate-800 mb-1">Không có lệnh đang điều chuyển</h3>
                <p class="text-slate-500 text-sm">Các lệnh sau khi tạo sẽ hiển thị ở đây.</p>
              </div>
              <div v-else class="divide-y divide-slate-200">
                <div v-for="lenh in pendingLenhDCNBList" :key="lenh.id" class="p-5 hover:bg-slate-50 transition-colors">
                  <div class="flex justify-between items-start mb-4">
                    <div>
                      <h4 class="font-bold text-lg text-slate-800 flex items-center gap-2">
                        {{ lenh.maLenh }}
                        <span v-if="!lenh.trangThai || lenh.trangThai === 'Pending'" class="px-2 py-0.5 text-xs rounded-full bg-amber-100 text-amber-700 font-medium">Pending</span>
                        <span v-else class="px-2 py-0.5 text-xs rounded-full bg-emerald-100 text-emerald-700 font-medium capitalize">{{ lenh.trangThai }}</span>
                      </h4>
                      <p class="text-sm text-slate-500 mt-1">Người tạo: <span class="font-medium text-slate-700">{{ lenh.nguoiTao }}</span> - {{ new Date(lenh.thoiGianTao).toLocaleString('vi-VN') }}</p>
                    </div>
                    <div class="flex gap-2">
                      <button @click="printLenhDcnb(lenh)" class="px-4 py-2 border border-blue-600 text-blue-600 rounded-lg hover:bg-blue-50 font-medium text-sm flex items-center gap-1 transition-colors">
                        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z"></path></svg>
                        In lệnh
                      </button>
                      <button @click="completeLenhDcnb(lenh)" :disabled="isCompletingLenh || lenh.trangThai === 'updated'" :class="['px-4 py-2 text-white rounded-lg font-medium text-sm transition-colors shadow-sm disabled:opacity-50', lenh.trangThai === 'updated' ? 'bg-slate-400 cursor-not-allowed' : 'bg-emerald-600 hover:bg-emerald-700']">
                        Hoàn thành lệnh
                      </button>
                    </div>
                  </div>
                  
                  <div class="bg-white border border-slate-200 rounded-lg overflow-hidden">
                    <table class="w-full text-sm">
                      <thead class="bg-slate-50 border-b border-slate-200 text-xs text-slate-500 uppercase">
                        <tr>
                          <th class="px-4 py-2 text-left font-semibold">Mã Hàng</th>
                          <th class="px-4 py-2 text-left font-semibold">Tên Sản Phẩm</th>
                          <th class="px-4 py-2 text-center font-semibold">NSX</th>
                          <th class="px-4 py-2 text-center font-semibold">HSD</th>
                          <th class="px-4 py-2 text-center font-semibold">Từ Vị trí</th>
                          <th class="px-4 py-2 text-center font-semibold">Đến Vị trí</th>
                          <th class="px-4 py-2 text-right font-semibold">Số Chẵn</th>
                          <th class="px-4 py-2 text-right font-semibold">Số Lẻ</th>
                        </tr>
                      </thead>
                      <tbody class="divide-y divide-slate-100">
                        <tr v-for="ct in lenh.chiTiets" :key="ct.id">
                          <td class="px-4 py-2 font-medium">{{ ct.maSanPham }}</td>
                          <td class="px-4 py-2 text-slate-600 truncate max-w-[200px]" :title="ct.tenSanPham">{{ ct.tenSanPham }}</td>
                          <td class="px-4 py-2 text-center text-slate-600">{{ formatDate(ct.ngaySanXuat) }}</td>
                          <td class="px-4 py-2 text-center text-slate-600">{{ formatDate(ct.hanSuDung) }}</td>
                          <td class="px-4 py-2 text-center font-bold text-amber-600">{{ ct.viTriDi }}</td>
                          <td class="px-4 py-2 text-center font-bold text-emerald-600">{{ ct.viTriDen }}</td>
                          <td class="px-4 py-2 text-right font-semibold">{{ ct.soLuongChan }}</td>
                          <td class="px-4 py-2 text-right font-semibold">{{ ct.soLuongLe }}</td>
                        </tr>
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div v-else-if="activeMenu === 'holdunhold'" class="bg-white rounded-xl shadow-sm border border-slate-200 h-full flex flex-col overflow-hidden">
          <!-- Header -->
          <div class="px-6 py-4 border-b border-slate-200 bg-slate-50 flex flex-wrap justify-between items-center gap-3">
            <div>
              <h2 class="text-xl font-bold text-slate-800 flex items-center gap-2">
                <svg class="w-6 h-6 text-amber-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                </svg>
                Hold / UnHold hàng hóa trong kho
              </h2>
              <p class="text-xs text-slate-500 mt-0.5">
                Nháy đúp vào dòng sản phẩm tại vị trí bất kỳ để thực hiện Hold hoặc UnHold. Hàng đang Hold sẽ không tính vào tồn khả dụng khi xuất.
              </p>
            </div>
            <button
              type="button"
              @click="refreshHoldUnHoldData"
              :disabled="loadingLayout"
              class="px-3.5 py-2 bg-blue-50 text-blue-700 hover:bg-blue-100 rounded-lg text-sm font-semibold flex items-center gap-1.5 border border-blue-200 transition-colors disabled:opacity-50"
            >
              <svg class="w-4 h-4" :class="{ 'animate-spin': loadingLayout }" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
              </svg>
              Làm mới
            </button>
          </div>

          <!-- Filter & Sort Bar -->
          <div class="px-6 py-3 bg-white border-b border-slate-200 flex flex-wrap items-center justify-between gap-3">
            <div class="flex flex-wrap items-center gap-3">
              <div class="relative">
                <input
                  v-model="holdProductFilter"
                  type="text"
                  list="hold-product-code-options"
                  placeholder="Lọc theo mã sản phẩm / tên SP / vị trí..."
                  class="pl-9 pr-8 py-1.5 border border-slate-300 rounded-lg text-sm w-72 focus:ring-2 focus:ring-amber-500 focus:border-amber-500 focus:outline-none"
                >
                <svg class="w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                </svg>
                <button
                  v-if="holdProductFilter"
                  type="button"
                  @click="holdProductFilter = ''"
                  class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600"
                  title="Xóa bộ lọc"
                >
                  ✕
                </button>
                <datalist id="hold-product-code-options">
                  <option v-for="p in productsList" :key="p.id || p.maSanPham" :value="p.maSanPham">
                    {{ p.maSanPham }} - {{ p.tenSanPham }}
                  </option>
                </datalist>
              </div>

              <div class="flex items-center gap-1 bg-slate-100 p-1 rounded-lg text-xs">
                <button
                  type="button"
                  @click="holdStatusFilter = 'all'"
                  :class="['px-2.5 py-1 rounded-md font-semibold transition-colors', holdStatusFilter === 'all' ? 'bg-white text-slate-800 shadow-sm' : 'text-slate-600 hover:text-slate-800']"
                >
                  Tất cả
                </button>
                <button
                  type="button"
                  @click="holdStatusFilter = 'hold'"
                  :class="['px-2.5 py-1 rounded-md font-semibold transition-colors', holdStatusFilter === 'hold' ? 'bg-amber-500 text-white shadow-sm' : 'text-slate-600 hover:text-slate-800']"
                >
                  Đang Hold ({{ holdTotalCount }})
                </button>
                <button
                  type="button"
                  @click="holdStatusFilter = 'normal'"
                  :class="['px-2.5 py-1 rounded-md font-semibold transition-colors', holdStatusFilter === 'normal' ? 'bg-emerald-600 text-white shadow-sm' : 'text-slate-600 hover:text-slate-800']"
                >
                  Bình thường
                </button>
              </div>
            </div>

            <div class="flex flex-wrap items-center gap-2 text-xs">
              <span class="text-slate-500 font-semibold">Sắp xếp:</span>
              <button
                type="button"
                @click="holdSortMode = 'dod_vitri'"
                :class="['px-3 py-1.5 rounded-lg font-semibold transition-colors', holdSortMode === 'dod_vitri' ? 'bg-blue-600 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200']"
              >
                DOD → Vị trí
              </button>
              <button
                type="button"
                @click="holdSortMode = 'vitri'"
                :class="['px-3 py-1.5 rounded-lg font-semibold transition-colors', holdSortMode === 'vitri' ? 'bg-blue-600 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200']"
              >
                Theo Vị trí
              </button>
              <button
                type="button"
                @click="exportHoldUnHoldExcel"
                :disabled="filteredHoldUnHoldRows.length === 0"
                class="ml-1 px-3 py-1.5 bg-emerald-50 text-emerald-700 hover:bg-emerald-100 disabled:opacity-50 disabled:cursor-not-allowed transition-colors border border-emerald-200 rounded-lg font-semibold flex items-center gap-1.5"
              >
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
                </svg>
                Download Excel
              </button>
            </div>
          </div>

          <!-- Table -->
          <div class="flex-1 overflow-auto relative">
            <div v-if="loadingLayout" class="absolute inset-0 flex items-center justify-center bg-white/60 z-20">
              <div class="animate-spin rounded-full h-10 w-10 border-b-2 border-amber-600"></div>
            </div>

            <table class="w-full text-sm border-collapse">
              <thead class="bg-slate-100 text-xs text-slate-600 uppercase sticky top-0 z-10 shadow-sm">
                <tr>
                  <th class="px-4 py-3 text-left font-bold border-b border-r border-slate-200 w-32">Vị trí</th>
                  <th class="px-3 py-3 text-center font-bold border-b border-r border-slate-200 w-24">Sức chứa</th>
                  <th class="px-3 py-3 text-center font-bold border-b border-r border-slate-200 w-28">Sử dụng hiện tại</th>
                  <th class="px-3 py-3 text-center font-bold border-b border-r border-slate-200 w-28">Sức chứa còn lại</th>
                  <th class="px-4 py-3 text-left font-bold border-b border-slate-200">Chi tiết các sản phẩm đang chứa (nháy đúp để Hold / UnHold)</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-200">
                <tr
                  v-for="row in filteredHoldUnHoldRows"
                  :key="row.key"
                  @dblclick="onHoldLocationRowDblClick(row)"
                  :class="[
                    'transition-colors',
                    row.hasHold ? 'bg-amber-50/40 hover:bg-amber-50/80' : 'bg-white hover:bg-blue-50/40'
                  ]"
                >
                  <td class="px-4 py-3 border-r border-slate-200 align-top">
                    <div class="font-black text-base text-slate-800">{{ row.maLocal }}</div>
                    <div v-if="row.item && (row.item.hang || row.item.cot)" class="text-[11px] text-slate-500">
                      Dãy: {{ row.item.hang || '-' }} • STT: {{ row.item.cot || '-' }}
                    </div>
                    <div v-if="row.item && row.item.palletWidth > 0 && row.item.palletLength > 0" class="text-[11px] font-semibold text-indigo-700 mt-0.5">
                      R{{ row.item.palletWidth }} × D{{ row.item.palletLength }} ({{ row.stats.blockStacking }} tầng)
                    </div>
                  </td>
                  <td class="px-3 py-3 text-center border-r border-slate-200 align-top font-bold text-slate-700">
                    {{ row.stats.isConfigured ? row.stats.capacity + ' PL' : '-' }}
                  </td>
                  <td class="px-3 py-3 text-center border-r border-slate-200 align-top font-bold text-amber-700">
                    {{ row.stats.used }} PL
                  </td>
                  <td class="px-3 py-3 text-center border-r border-slate-200 align-top font-black">
                    <span
                      v-if="row.stats.isConfigured"
                      class="inline-block px-2 py-0.5 rounded-full text-xs"
                      :class="row.stats.remaining > 0 ? 'bg-emerald-100 text-emerald-800 border border-emerald-300' : 'bg-red-100 text-red-700 border border-red-300'"
                    >
                      {{ row.stats.remaining > 0 ? row.stats.remaining + ' PL' : 'Đầy (0)' }}
                    </span>
                    <span v-else class="text-slate-400 text-xs font-normal">-</span>
                  </td>
                  <td class="px-4 py-2.5 align-top">
                    <div class="space-y-1.5">
                      <div
                        v-for="st in row.sortedStockItems"
                        :key="st.id"
                        @dblclick.stop="openHoldUnHoldModal(st)"
                        title="Nháy đúp để mở màn hình Hold / UnHold"
                        class="flex flex-wrap items-center justify-between gap-2 px-3 py-2 rounded-lg border text-xs cursor-pointer select-none transition-all hover:shadow-sm"
                        :class="st.isHold
                          ? 'bg-amber-100/90 border-amber-400 text-amber-950 hover:bg-amber-200/80'
                          : 'bg-slate-50 border-slate-200 text-slate-700 hover:bg-blue-50 hover:border-blue-300'"
                      >
                        <div class="flex items-center gap-2 min-w-0">
                          <span
                            v-if="st.isHold"
                            class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-[10px] font-black bg-red-600 text-white shrink-0 uppercase tracking-wide"
                          >
                            HOLD
                          </span>
                          <span
                            v-else
                            class="inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-semibold bg-emerald-100 text-emerald-700 border border-emerald-200 shrink-0"
                          >
                            Bình thường
                          </span>
                          <span class="font-bold shrink-0 text-blue-700">{{ st.maHang }}</span>
                          <span class="truncate font-medium">{{ st.tenSanPham }}</span>
                          <span v-if="st.isHold && st.holdNote" class="text-[11px] text-amber-800 italic truncate max-w-[180px]" :title="st.holdNote">
                            ({{ st.holdNote }})
                          </span>
                        </div>
                        <div class="flex items-center gap-2 shrink-0">
                          <span class="font-bold text-slate-900">
                            Tổng: {{ (st.tong || 0).toLocaleString('vi-VN') }}
                            <span class="text-slate-600 font-semibold">({{ st.chan }} chẵn<span v-if="st.le > 0"> / {{ st.le }} lẻ</span>)</span>
                          </span>
                          <span v-if="st.ngaySanXuat" class="text-[11px] text-slate-500">NSX: {{ formatDate(st.ngaySanXuat) }}</span>
                          <span v-if="st.hanSuDung" class="text-[11px] text-slate-500">HSD: {{ formatDate(st.hanSuDung) }}</span>
                          <span
                            v-if="st.dodLabel"
                            class="px-2 py-0.5 rounded text-[10px] font-bold whitespace-nowrap"
                            :style="{ backgroundColor: st.dodBgColor || '#E2E8F0', color: st.dodTextColor || '#1E293B' }"
                          >
                            {{ st.dodLabel }}
                          </span>
                        </div>
                      </div>
                    </div>
                  </td>
                </tr>
                <tr v-if="filteredHoldUnHoldRows.length === 0">
                  <td colspan="5" class="px-6 py-12 text-center text-slate-400">
                    Không có sản phẩm tồn kho phù hợp bộ lọc
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <div v-else-if="activeMenu === 'scanchungtu'" class="bg-white rounded-xl shadow-sm border border-slate-200 h-full flex flex-col overflow-hidden">
          <ScanChungTu
            :khohang-id="khohangInfo?.id"
            :khohang-name="khohangInfo?.name"
            :nhanvien-info="nhanvienInfo"
          />
        </div>

        <div v-else-if="activeMenu === 'baocao'" class="bg-white rounded-xl shadow-sm border border-slate-200 h-full flex flex-col overflow-hidden">
          
          <!-- Report Menu (Grid of Cards) -->
          <div v-if="!activeReport" class="p-8 h-full bg-slate-50 overflow-y-auto">
            <h2 class="text-2xl font-bold text-slate-800 mb-6">Danh mục Báo cáo</h2>
            <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
              <!-- Báo cáo tồn kho Card -->
              <div @click="openReport('tonkho')" class="bg-white p-6 rounded-xl shadow-sm border border-slate-200 hover:shadow-md hover:border-blue-300 transition-all cursor-pointer group flex flex-col items-center text-center">
                <div class="w-16 h-16 bg-blue-50 text-blue-600 rounded-full flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 17v-2m3 2v-4m3 4v-6m2 10H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
                </div>
                <h3 class="font-bold text-lg text-slate-800 mb-2">Báo cáo tồn kho</h3>
                <p class="text-sm text-slate-500">Xem danh sách hàng hoá hiện đang tồn trong kho theo thời gian thực.</p>
              </div>

              <!-- Báo cáo nhập xuất Card -->
              <div @click="openReport('nhapxuat')" class="bg-white p-6 rounded-xl shadow-sm border border-slate-200 hover:shadow-md hover:border-emerald-300 transition-all cursor-pointer group flex flex-col items-center text-center">
                <div class="w-16 h-16 bg-emerald-50 text-emerald-600 rounded-full flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l-4-4"></path></svg>
                </div>
                <h3 class="font-bold text-lg text-slate-800 mb-2">Báo cáo nhập xuất</h3>
                <p class="text-sm text-slate-500">Xem danh sách phát sinh nhập xuất hàng hoá theo ngày.</p>
              </div>
              
              <!-- Báo cáo đếm kho Card -->
              <div @click="openReport('demkho')" class="bg-white p-6 rounded-xl shadow-sm border border-slate-200 hover:shadow-md hover:border-amber-300 transition-all cursor-pointer group flex flex-col items-center text-center">
                <div class="w-16 h-16 bg-amber-50 text-amber-600 rounded-full flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2"></path></svg>
                </div>
                <h3 class="font-bold text-lg text-slate-800 mb-2">Báo cáo đếm kho</h3>
                <p class="text-sm text-slate-500">Kiểm duyệt kết quả đếm kho thực tế và xem lịch sử đếm kho.</p>
              </div>

              <!-- Báo cáo điều chuyển Card -->
              <div @click="openReport('dieuchuyen')" class="bg-white p-6 rounded-xl shadow-sm border border-slate-200 hover:shadow-md hover:border-indigo-300 transition-all cursor-pointer group flex flex-col items-center text-center">
                <div class="w-16 h-16 bg-indigo-50 text-indigo-600 rounded-full flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l-4-4"></path></svg>
                </div>
                <h3 class="font-bold text-lg text-slate-800 mb-2">Báo cáo điều chuyển</h3>
                <p class="text-sm text-slate-500">Xem lịch sử các lệnh điều chuyển nội bộ giữa các vị trí.</p>
              </div>

              <!-- Báo cáo cập nhật kho Card -->
              <div @click="openReport('capnhatkho')" class="bg-white p-6 rounded-xl shadow-sm border border-slate-200 hover:shadow-md hover:border-cyan-300 transition-all cursor-pointer group flex flex-col items-center text-center">
                <div class="w-16 h-16 bg-cyan-50 text-cyan-600 rounded-full flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"></path></svg>
                </div>
                <h3 class="font-bold text-lg text-slate-800 mb-2">Báo cáo cập nhật kho</h3>
                <p class="text-sm text-slate-500">Kiểm tra đối chiếu cập nhật tồn kho từ phiếu phát sinh, phát hiện lệch/lỗi và chạy Reupdate.</p>
              </div>

              <!-- Báo cáo DOD Card -->
              <div @click="openReport('dod')" class="bg-white p-6 rounded-xl shadow-sm border border-slate-200 hover:shadow-md hover:border-rose-300 transition-all cursor-pointer group flex flex-col items-center text-center">
                <div class="w-16 h-16 bg-rose-50 text-rose-600 rounded-full flex items-center justify-center mb-4 group-hover:scale-110 transition-transform">
                  <svg class="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"></path></svg>
                </div>
                <h3 class="font-bold text-lg text-slate-800 mb-2">DOD</h3>
                <p class="text-sm text-slate-500">Báo cáo hạn sử dụng theo DOD Rules, đánh dấu nhãn, đề xuất xử lý và xuất Excel DOD.</p>
              </div>
            </div>
          </div>

          <!-- Báo Cáo Tồn Kho View -->
          <div v-else-if="activeReport === 'tonkho'" class="flex flex-col h-full overflow-hidden">
            <div class="px-6 py-5 border-b border-slate-200 bg-slate-50 flex justify-between items-center">
              <div class="flex items-center gap-4">
                <button @click="closeReport" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors" title="Quay lại danh mục báo cáo">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
                </button>
                <div>
                  <h2 class="text-xl font-bold text-slate-800">Báo cáo tồn kho</h2>
                  <p class="text-sm text-slate-500 mt-1">
                    Danh sách tồn kho hàng hiện tại 
                    <span class="font-bold text-blue-600 ml-2" v-if="khohangInfo">Mã Kho: {{ khohangInfo.name }}</span>
                  </p>
                </div>
              </div>
              <div class="flex items-center gap-2">
                <button @click="openReport('dod')" class="px-4 py-2 bg-rose-50 text-rose-700 hover:bg-rose-100 transition-colors border border-rose-200 rounded-lg shadow-sm flex items-center gap-2 font-semibold">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"></path></svg>
                  Báo cáo DOD
                </button>
                <button @click="exportBaocaoTonKhoExcel" :disabled="filteredBaocaoTonKhoData.length === 0" class="px-4 py-2 bg-emerald-50 text-emerald-600 hover:bg-emerald-100 disabled:opacity-50 disabled:cursor-not-allowed transition-colors border border-emerald-200 rounded-lg shadow-sm flex items-center gap-2 font-medium">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
                  Kết xuất Excel
                </button>
              </div>
            </div>

            <!-- Tab bar Báo cáo tồn kho -->
            <div class="bg-white px-4 border-b border-slate-200 mt-4 rounded-xl shadow-sm">
              <div class="flex space-x-6">
                <button @click="baocaoTonKhoActiveTab = 'Thành phẩm'" :class="baocaoTonKhoActiveTab === 'Thành phẩm' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="py-3 px-2 flex items-center gap-2">
                  Nước
                  <span class="bg-blue-100 text-blue-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoTonKhoThanhPhamCount }}</span>
                </button>
                <button @click="baocaoTonKhoActiveTab = 'Vỏ'" :class="baocaoTonKhoActiveTab === 'Vỏ' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="py-3 px-2 flex items-center gap-2">
                  Vỏ
                  <span class="bg-amber-100 text-amber-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoTonKhoVoCount }}</span>
                </button>
                <button @click="baocaoTonKhoActiveTab = 'Hàng đổi 1-1'" :class="baocaoTonKhoActiveTab === 'Hàng đổi 1-1' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="py-3 px-2 flex items-center gap-2">
                  Hàng đổi 1-1
                  <span class="bg-emerald-100 text-emerald-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoTonKhoDoi11Count }}</span>
                </button>
                <button @click="baocaoTonKhoActiveTab = 'Hàng trả về'" :class="baocaoTonKhoActiveTab === 'Hàng trả về' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="py-3 px-2 flex items-center gap-2">
                  Hàng trả về
                  <span class="bg-red-100 text-red-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoTonKhoTraVeCount }}</span>
                </button>
                <button @click="baocaoTonKhoActiveTab = 'Hàng xuất nhầm'" :class="baocaoTonKhoActiveTab === 'Hàng xuất nhầm' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="py-3 px-2 flex items-center gap-2">
                  Hàng xuất nhầm
                  <span class="bg-purple-100 text-purple-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoTonKhoXuatNhamCount }}</span>
                </button>
              </div>
            </div>
            
            <div class="flex-1 overflow-auto custom-scrollbar p-0">
              <div v-if="baocaoTonKhoActiveTab === 'Thành phẩm'" class="p-4 bg-white min-w-max">
                <!-- Header giống biểu mẫu Nước (TM.WH.FO.04) -->
                <div class="border border-black flex items-stretch bg-[#BDD7EE]">
                  <div class="w-[320px] px-4 py-2 border-r border-black flex items-center justify-center shrink-0">
                    <img src="/logo-thanhmy.png" alt="Thanh My In.,JSC" class="h-11 w-auto object-contain" />
                  </div>
                  <div class="flex-1 px-4 py-2 border-r border-black flex items-center">
                    <span class="text-2xl font-bold text-black tracking-wide">BÁO CÁO TỒN KHO</span>
                  </div>
                  <div class="w-[100px] shrink-0"></div>
                </div>
                <div class="flex justify-end pr-[120px] py-1">
                  <span class="text-xs font-bold text-black">TM.WH.FO.04</span>
                </div>
                <div class="border-t border-l border-r border-black flex items-stretch bg-white text-xs font-bold text-black h-7">
                  <div class="flex-1 border-r border-black"></div>
                  <div class="w-[90px] border-r border-black"></div>
                  <div class="flex-1 border-r border-black"></div>
                  <div class="w-[240px] px-3 flex items-center justify-start">
                    <span>{{ baocaoTonKhoDateEn }}</span>
                  </div>
                </div>

                <table class="w-full text-left border-collapse text-sm whitespace-nowrap border border-black">
                  <thead>
                    <tr class="bg-[#9BC2E6] text-black">
                      <th class="py-2.5 px-3 font-bold border border-black text-center">VỊ TRÍ</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">MÃ HÀNG</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">TÊN SẢN PHẨM</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">HẠN SỬ DỤNG</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">% HẠN SỬ DỤNG CÒN LẠI</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">SỐ LƯỢNG PALLET CHẴN</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">SỐ THÙNG LẺ</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">ĐỊNH LƯỢNG (CS/PL)</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">TỔNG</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">GHI CHÚ</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">TRẠNG THÁI D.O.D</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">TRẠNG THÁI HOLD</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">NGÀY SẢN XUẤT</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">Shelf life (ngày)</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">DÃY HÀNG</th>
                      <th class="py-2.5 px-3 font-bold border border-black text-center">STT DÃY HÀNG</th>
                    </tr>
                  </thead>
                  <tbody>
                    <tr v-if="baocaoTonKhoLoading" class="bg-white">
                      <td colspan="16" class="py-8 text-center text-slate-500 border border-black">Đang tải dữ liệu...</td>
                    </tr>
                    <tr v-else-if="filteredBaocaoTonKhoData.length === 0" class="bg-white">
                      <td colspan="16" class="py-8 text-center text-slate-500 border border-black">Không có dữ liệu tồn kho</td>
                    </tr>
                    <template v-else>
                      <tr v-for="item in filteredBaocaoTonKhoData" :key="item.id" :class="item.isHold ? 'bg-amber-50 hover:bg-amber-100/70 transition-colors' : 'bg-white hover:bg-blue-50/40 transition-colors'">
                        <td class="py-1.5 px-3 border border-black font-bold text-black">{{ item.viTri }}</td>
                        <td class="py-1.5 px-3 border border-black font-bold text-black text-right">{{ item.maHang }}</td>
                        <td class="py-1.5 px-3 border border-black min-w-[220px] text-black" :title="item.tenSanPham || productsList.find(p => p.maSanPham === item.maHang)?.tenSanPham || ''">{{ item.tenSanPham || productsList.find(p => p.maSanPham === item.maHang)?.tenSanPham || '' }}</td>
                        <td class="py-1.5 px-3 border border-black font-bold text-black text-right">{{ item.hanSuDung ? new Date(item.hanSuDung).toLocaleDateString('vi-VN') : '' }}</td>
                        <td class="py-1.5 px-3 border border-black font-bold text-black text-right">{{ getRemainingShelfLifePercentage(item.ngaySanXuat, item.hanSuDung) }}</td>
                        <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.soLuongPalletChan !== null && item.soLuongPalletChan !== 0 ? item.soLuongPalletChan : '' }}</td>
                        <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.soThungLe !== null && item.soThungLe !== 0 ? item.soThungLe.toLocaleString('vi-VN') : '' }}</td>
                        <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.dinhLuong !== null && item.dinhLuong !== 0 ? item.dinhLuong : '' }}</td>
                        <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.tong !== null && item.tong !== 0 ? item.tong.toLocaleString('vi-VN') : '' }}</td>
                        <td class="py-1.5 px-3 border border-black text-black min-w-[100px]">
                          <div>{{ item.ghiChu || '' }}</div>
                          <div v-if="item.isHold && item.holdNote" class="text-[11px] text-amber-800 font-semibold mt-0.5">
                            [Hold] {{ item.holdNote }}
                          </div>
                          <div v-if="item.dodMarked || item.dodDeXuat" class="text-[11px] text-blue-700 font-semibold mt-0.5">
                            <span v-if="item.dodMarked">[Nhãn: {{ item.dodNhan || item.dodLevel }}] </span>
                            <span v-if="item.dodDeXuat">{{ item.dodDeXuat }}</span>
                          </div>
                        </td>
                        <td
                          class="py-1.5 pr-3 border border-black font-bold text-left"
                          :style="{ ...getDodCellStyle(item), paddingLeft: '2ch' }"
                          :title="item.dodDeXuat ? `Đề xuất: ${item.dodDeXuat} (${item.dodTrangThaiXuLy || ''})` : ''"
                        >
                          {{ item.trangThaiDOD || 'Normal / Bình thường' }}
                        </td>
                        <td class="py-1.5 px-3 border border-black text-center font-bold" :title="item.isHold && item.holdNote ? `Lý do: ${item.holdNote}` : ''">
                          <span v-if="item.isHold" class="inline-block px-2 py-0.5 rounded bg-red-600 text-white text-xs font-black">Hold</span>
                          <span v-else class="text-emerald-700 text-xs font-semibold">UnHold</span>
                        </td>
                        <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.ngaySanXuat ? new Date(item.ngaySanXuat).toLocaleDateString('vi-VN') : '' }}</td>
                        <td class="py-1.5 px-3 border border-black text-right text-black">{{ getProductShelfLife(item) }}</td>
                        <td class="py-1.5 px-3 border border-black text-black">{{ parseViTri(item.viTri).day }}</td>
                        <td class="py-1.5 px-3 border border-black text-black">{{ parseViTri(item.viTri).stt }}</td>
                      </tr>
                    </template>
                  </tbody>
                </table>
              </div>

              <div v-else-if="baocaoTonKhoActiveTab === 'Vỏ'" class="p-4 bg-white min-w-max">
                <!-- Header giống biểu mẫu TM.WH.FO.04 -->
                <div class="border border-black flex items-stretch bg-white">
                  <div class="w-[260px] px-3 py-2 border-r border-black flex items-center justify-center shrink-0">
                    <img src="/logo-thanhmy.png" alt="Thanh My In.,JSC" class="h-12 w-auto object-contain" />
                  </div>
                  <div class="flex-1 px-4 py-2 flex items-center">
                    <span class="text-xl font-bold text-black tracking-wide">BÁO CÁO TỒN KHO</span>
                  </div>
                </div>
                <div class="flex justify-end mt-1">
                  <span class="text-xs font-bold text-black">TM.WH.FO.04</span>
                </div>
                <div class="flex items-center gap-6 mb-3 text-sm font-bold text-black">
                  <span>Ngày báo cáo:</span>
                  <span>{{ baocaoTonKhoDateShort }}</span>
                </div>

                <!-- Bảng chính (trái) & BẢNG TỔNG (phải) -->
                <div class="flex items-start gap-8">
                  <div class="flex-1">
                    <table class="w-full text-left border-collapse text-sm whitespace-nowrap border border-black">
                      <thead>
                        <tr class="bg-[#70AD47] text-black">
                          <th class="py-2 px-3 font-bold border border-black text-center">Vị trí</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Mã hàng</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Tên hàng</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Chẵn</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Lẻ</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Định lượng</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Tổng</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">GHI CHÚ</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Trạng thái Hold</th>
                        </tr>
                      </thead>
                      <tbody>
                        <tr v-if="baocaoTonKhoLoading" class="bg-white">
                          <td colspan="9" class="py-8 text-center text-slate-500 border border-black">Đang tải dữ liệu...</td>
                        </tr>
                        <tr v-else-if="filteredBaocaoTonKhoData.length === 0" class="bg-white">
                          <td colspan="9" class="py-8 text-center text-slate-500 border border-black">Không có dữ liệu tồn kho</td>
                        </tr>
                        <template v-else>
                          <tr v-for="item in filteredBaocaoTonKhoData" :key="item.id" :class="item.isHold ? 'bg-amber-50 hover:bg-amber-100/70 transition-colors' : 'bg-white hover:bg-emerald-50/40 transition-colors'">
                            <td class="py-1.5 px-3 border border-black text-black">{{ item.viTri }}</td>
                            <td class="py-1.5 px-3 border border-black font-bold text-black text-right">{{ item.maHang }}</td>
                            <td class="py-1.5 px-3 border border-black min-w-[220px] text-black" :title="item.tenSanPham || productsList.find(p => p.maSanPham === item.maHang)?.tenSanPham || ''">{{ item.tenSanPham || productsList.find(p => p.maSanPham === item.maHang)?.tenSanPham || '' }}</td>
                            <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.soLuongPalletChan !== null && item.soLuongPalletChan !== 0 ? item.soLuongPalletChan.toLocaleString('vi-VN') : '' }}</td>
                            <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.soThungLe !== null && item.soThungLe !== 0 ? item.soThungLe.toLocaleString('vi-VN') : '' }}</td>
                            <td class="py-1.5 px-3 border border-black text-right text-black">{{ item.dinhLuong !== null && item.dinhLuong !== 0 ? item.dinhLuong.toLocaleString('vi-VN') : '' }}</td>
                            <td class="py-1.5 px-3 border border-black text-right font-medium text-black">{{ item.tong !== null && item.tong !== 0 ? item.tong.toLocaleString('vi-VN') : '-' }}</td>
                            <td class="py-1.5 px-3 border border-black text-black min-w-[100px]">{{ item.ghiChu || (item.isHold ? item.holdNote : '') || '' }}</td>
                            <td class="py-1.5 px-3 border border-black text-center font-bold">
                              <span v-if="item.isHold" class="inline-block px-2 py-0.5 rounded bg-red-600 text-white text-xs font-black">Hold</span>
                              <span v-else class="text-emerald-700 text-xs font-semibold">UnHold</span>
                            </td>
                          </tr>
                        </template>
                      </tbody>
                    </table>
                  </div>

                  <!-- BẢNG TỔNG bên phải -->
                  <div class="w-[260px] shrink-0 -mt-7">
                    <div class="font-bold text-base text-[#C00000] mb-1">BẢNG TỔNG</div>
                    <table class="w-full border-collapse text-sm whitespace-nowrap border border-black">
                      <thead>
                        <tr class="bg-[#70AD47] text-black">
                          <th class="py-2 px-3 font-bold border border-black text-center">Mã hàng</th>
                          <th class="py-2 px-3 font-bold border border-black text-center">Số lượng</th>
                        </tr>
                      </thead>
                      <tbody>
                        <tr v-if="baocaoTonKhoVoSummary.length === 0" class="bg-white">
                          <td colspan="2" class="py-4 text-center text-slate-500 border border-black">-</td>
                        </tr>
                        <tr v-else v-for="sumItem in baocaoTonKhoVoSummary" :key="sumItem.maHang" class="bg-white hover:bg-emerald-50/40">
                          <td class="py-1.5 px-3 border border-black font-bold text-black text-right">{{ sumItem.maHang }}</td>
                          <td class="py-1.5 px-3 border border-black font-bold text-black text-right">{{ sumItem.soLuong !== 0 ? sumItem.soLuong.toLocaleString('vi-VN') : '-' }}</td>
                        </tr>
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>

              <table v-else class="w-full text-left border-collapse text-sm whitespace-nowrap">
                <thead class="bg-slate-100 sticky top-0 z-10 shadow-sm">
                  <tr>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">VỊ TRÍ</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">MÃ HÀNG</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">TÊN SẢN PHẨM</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">HẠN SỬ DỤNG</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">% HSD CÒN LẠI</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SL PALLET CHẴN</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SỐ THÙNG LẺ</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">ĐỊNH LƯỢNG (CS/PL)</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">TỔNG</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">GHI CHÚ</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">TRẠNG THÁI D.O.D</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">TRẠNG THÁI HOLD</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">NGÀY SẢN XUẤT</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">Shelf life (ngày)</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">DÃY HÀNG</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-slate-200">STT DÃY HÀNG</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-if="baocaoTonKhoLoading" class="bg-white">
                    <td colspan="16" class="py-8 text-center text-slate-500">Đang tải dữ liệu...</td>
                  </tr>
                  <tr v-else-if="filteredBaocaoTonKhoData.length === 0" class="bg-white">
                    <td colspan="16" class="py-8 text-center text-slate-500">Không có dữ liệu tồn kho</td>
                  </tr>
                  <template v-else>
                    <tr v-for="item in filteredBaocaoTonKhoData" :key="item.id" :class="item.isHold ? 'border-b border-slate-100 bg-amber-50 hover:bg-amber-100/70 transition-colors' : 'border-b border-slate-100 hover:bg-blue-50/50 transition-colors'">
                      <td class="py-2 px-4 border-r border-slate-100">{{ item.viTri }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 font-semibold">{{ item.maHang }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 min-w-[200px] truncate max-w-xs" :title="item.tenSanPham || productsList.find(p => p.maSanPham === item.maHang)?.tenSanPham || ''">{{ item.tenSanPham || productsList.find(p => p.maSanPham === item.maHang)?.tenSanPham || '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-slate-600">{{ item.hanSuDung ? new Date(item.hanSuDung).toLocaleDateString('vi-VN') : '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-center font-medium text-slate-600">{{ getRemainingShelfLifePercentage(item.ngaySanXuat, item.hanSuDung) }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-right">{{ item.soLuongPalletChan !== null && item.soLuongPalletChan !== 0 ? item.soLuongPalletChan : '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-right">{{ item.soThungLe !== null && item.soThungLe !== 0 ? item.soThungLe.toLocaleString('vi-VN') : '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-right">{{ item.dinhLuong !== null && item.dinhLuong !== 0 ? item.dinhLuong : '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-right font-bold text-slate-900">{{ item.tong !== null && item.tong !== 0 ? item.tong.toLocaleString('vi-VN') : '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100">{{ item.ghiChu || (item.isHold ? item.holdNote : '') || '' }}</td>
                      <td class="py-2 pr-4 border-r border-slate-100 font-bold text-left" :style="{ ...getDodCellStyle(item), paddingLeft: '2ch' }">{{ item.trangThaiDOD || 'Normal / Bình thường' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-center">
                        <span v-if="item.isHold" class="inline-block px-2 py-0.5 rounded bg-red-600 text-white text-xs font-black">Hold</span>
                        <span v-else class="text-emerald-700 text-xs font-semibold">UnHold</span>
                      </td>
                      <td class="py-2 px-4 border-r border-slate-100 text-slate-600">{{ item.ngaySanXuat ? new Date(item.ngaySanXuat).toLocaleDateString('vi-VN') : '' }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-right text-slate-600">{{ getProductShelfLife(item) }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-slate-600">{{ parseViTri(item.viTri).day }}</td>
                      <td class="py-2 px-4 text-slate-600">{{ parseViTri(item.viTri).stt }}</td>
                    </tr>
                  </template>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Báo Cáo Nhập Xuất View -->
          <div v-else-if="activeReport === 'nhapxuat'" class="flex flex-col h-full overflow-hidden">
            <NhapXuatReport :default-khohang-id="khohangInfo?.id" @close="closeReport" />
          </div>

          <!-- Báo Cáo Đếm Kho View -->
          <div v-else-if="activeReport === 'demkho'" class="flex flex-col h-full overflow-hidden">
            <div class="px-6 py-5 border-b border-slate-200 bg-slate-50 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
              <div class="flex items-center gap-4">
                <button @click="closeReport" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors" title="Quay lại danh mục báo cáo">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
                </button>
                <div>
                  <h2 class="text-xl font-bold text-slate-800">Báo cáo đếm kho</h2>
                  <p class="text-sm text-slate-500 mt-1">
                    Danh sách các phiên đếm kho
                    <span class="font-bold text-amber-600 ml-2" v-if="khohangInfo">Mã Kho: {{ khohangInfo.name }}</span>
                  </p>
                </div>
              </div>
            </div>
            
            <div class="px-6 pt-4 border-b border-slate-200 bg-white shrink-0">
              <div class="flex space-x-6">
                <button @click="activeBaocaoDemKhoTab = 'choduyet'" :class="activeBaocaoDemKhoTab === 'choduyet' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2 flex items-center gap-2 transition-colors">
                  Chờ duyệt
                  <span v-if="pendingDemKhoReports.length > 0" class="bg-amber-100 text-amber-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ pendingDemKhoReports.length }}</span>
                </button>
                <button @click="activeBaocaoDemKhoTab = 'lichsu'" :class="activeBaocaoDemKhoTab === 'lichsu' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2 transition-colors">
                  Lịch sử đếm kho
                </button>
              </div>
            </div>

            <div class="flex-1 overflow-auto custom-scrollbar p-0 bg-slate-50/50">
              <!-- Tab Chờ duyệt -->
              <div v-if="activeBaocaoDemKhoTab === 'choduyet'">
                <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
                  <thead class="bg-slate-100 sticky top-0 z-10 shadow-sm">
                    <tr>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">ID</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">VỊ TRÍ</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">THỜI GIAN TẠO</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">NGƯỜI ĐẾM</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">GHI CHÚ</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-slate-200 text-center">THAO TÁC</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-slate-100 bg-white">
                    <tr v-if="baocaoDemKhoLoading" class="bg-white">
                      <td colspan="6" class="py-8 text-center text-slate-500">Đang tải dữ liệu...</td>
                    </tr>
                    <tr v-else-if="pendingDemKhoReports.length === 0" class="bg-white">
                      <td colspan="6" class="py-8 text-center text-slate-500">Không có phiếu đếm kho nào cần duyệt.</td>
                    </tr>
                    <tr v-for="item in pendingDemKhoReports" :key="item.id" @dblclick="openDemKhoReportDetail(item)" class="hover:bg-blue-50/50 transition-colors cursor-pointer group">
                      <td class="py-3 px-4 border-r border-slate-100 font-bold text-slate-700">#{{ item.id }}</td>
                      <td class="py-3 px-4 border-r border-slate-100 font-bold text-blue-700">{{ item.viTri }}</td>
                      <td class="py-3 px-4 border-r border-slate-100">{{ formatDate(item.thoiGianTao, true) }}</td>
                      <td class="py-3 px-4 border-r border-slate-100">{{ item.nguoiDem }}</td>
                      <td class="py-3 px-4 border-r border-slate-100 truncate max-w-[200px]" :title="item.ghiChu">{{ item.ghiChu }}</td>
                      <td class="py-2 px-4 text-center">
                        <button @click.stop="openDemKhoReportDetail(item)" class="px-3 py-1.5 bg-white border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 text-xs font-semibold mr-2 transition-colors">Chi tiết</button>
                        <button @click.stop="duyetDemKho(item.id)" class="px-3 py-1.5 bg-blue-600 text-white rounded-lg hover:bg-blue-700 text-xs font-bold mr-2 transition-colors shadow-sm">Duyệt</button>
                        <button @click.stop="khongDuyetDemKho(item.id)" class="px-3 py-1.5 bg-red-50 text-red-600 border border-red-200 rounded-lg hover:bg-red-100 text-xs font-semibold transition-colors">Không Duyệt</button>
                      </td>
                    </tr>
                  </tbody>
                </table>
              </div>
              
              <!-- Tab Lịch sử -->
              <div v-else-if="activeBaocaoDemKhoTab === 'lichsu'">
                <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
                  <thead class="bg-slate-100 sticky top-0 z-10 shadow-sm">
                    <tr>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">ID</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">VỊ TRÍ</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">THỜI GIAN TẠO</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">NGƯỜI ĐẾM</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">TRẠNG THÁI</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">NGƯỜI DUYỆT</th>
                      <th class="py-3 px-4 font-semibold text-slate-700 border-b border-slate-200">THỜI GIAN DUYỆT</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-slate-100 bg-white">
                    <tr v-if="baocaoDemKhoLoading" class="bg-white">
                      <td colspan="7" class="py-8 text-center text-slate-500">Đang tải dữ liệu...</td>
                    </tr>
                    <tr v-else-if="historyDemKhoReports.length === 0" class="bg-white">
                      <td colspan="7" class="py-8 text-center text-slate-500">Chưa có lịch sử đếm kho.</td>
                    </tr>
                    <tr v-for="item in historyDemKhoReports" :key="item.id" @dblclick="openDemKhoReportDetail(item)" class="hover:bg-slate-50 transition-colors cursor-pointer group" title="Nháy đúp để xem chi tiết">
                      <td class="py-3 px-4 border-r border-slate-100 font-bold text-slate-700">#{{ item.id }}</td>
                      <td class="py-3 px-4 border-r border-slate-100 font-bold text-slate-800">{{ item.viTri }}</td>
                      <td class="py-3 px-4 border-r border-slate-100">{{ formatDate(item.thoiGianTao, true) }}</td>
                      <td class="py-3 px-4 border-r border-slate-100">{{ item.nguoiDem }}</td>
                      <td class="py-3 px-4 border-r border-slate-100 text-center">
                        <span :class="item.trangThai === 'Duyệt' ? 'bg-emerald-100 text-emerald-700' : 'bg-red-100 text-red-700'" class="px-2.5 py-1 rounded-full text-xs font-bold">
                          {{ item.trangThai }}
                        </span>
                      </td>
                      <td class="py-3 px-4 border-r border-slate-100">{{ item.nguoiDuyet }}</td>
                      <td class="py-3 px-4">{{ item.thoiGianDuyet ? formatDate(item.thoiGianDuyet, true) : '-' }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          <!-- Báo Cáo Điều Chuyển View -->
          <div v-else-if="activeReport === 'dieuchuyen'" class="flex flex-col h-full overflow-hidden">
            <div class="px-6 py-5 border-b border-slate-200 bg-slate-50 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
              <div class="flex items-center gap-4">
                <button @click="closeReport" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors" title="Quay lại danh mục báo cáo">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
                </button>
                <div>
                  <h2 class="text-xl font-bold text-slate-800">Báo cáo điều chuyển hàng nội bộ</h2>
                  <p class="text-sm text-slate-500 mt-1">
                    Danh sách các lệnh điều chuyển nội bộ đã thực hiện
                    <span class="font-bold text-indigo-600 ml-2" v-if="khohangInfo">Mã Kho: {{ khohangInfo.name }}</span>
                  </p>
                </div>
              </div>
              
              <div class="flex flex-wrap items-center gap-3">
                <div class="flex flex-wrap items-center gap-3 bg-slate-100 p-1.5 rounded-lg border border-slate-200">
                  <div class="flex items-center gap-2">
                    <span class="text-xs font-semibold text-slate-500">Từ ngày:</span>
                    <input type="date" v-model="dieuChuyenFromDate" class="border border-slate-300 rounded px-2 py-1 text-sm focus:outline-none focus:ring-1 focus:ring-blue-500 bg-white">
                  </div>
                  <div class="flex items-center gap-2">
                    <span class="text-xs font-semibold text-slate-500">Đến ngày:</span>
                    <input type="date" v-model="dieuChuyenToDate" class="border border-slate-300 rounded px-2 py-1 text-sm focus:outline-none focus:ring-1 focus:ring-blue-500 bg-white">
                  </div>
                  <button @click="fetchBaocaoDieuChuyen" class="px-4 py-1.5 bg-blue-600 hover:bg-blue-700 text-white rounded text-sm font-bold transition-colors shadow-sm">
                    Thực hiện
                  </button>
                </div>
                <button @click="exportBaocaoDieuChuyenExcel" :disabled="baocaoDieuChuyenData.length === 0" class="px-4 py-2 bg-emerald-50 text-emerald-600 hover:bg-emerald-100 disabled:opacity-50 disabled:cursor-not-allowed transition-colors border border-emerald-200 rounded-lg shadow-sm flex items-center gap-2 font-medium">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
                  Kết xuất Excel
                </button>
              </div>
            </div>
            
            <div class="flex-1 overflow-auto custom-scrollbar p-0">
              <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
                <thead class="bg-slate-100 sticky top-0 z-10 shadow-sm">
                  <tr>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">MÃ LỆNH</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">THỜI GIAN HT</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">NGƯỜI THỰC HIỆN</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">MÃ SP</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">TÊN SẢN PHẨM</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">TỪ VỊ TRÍ</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200">ĐẾN VỊ TRÍ</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SL CHẴN</th>
                    <th class="py-3 px-4 font-semibold text-slate-700 border-b border-slate-200 text-right">SL LẺ</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-slate-100 bg-white">
                  <tr v-if="baocaoDieuChuyenLoading" class="bg-white">
                    <td colspan="9" class="py-8 text-center text-slate-500">Đang tải dữ liệu...</td>
                  </tr>
                  <tr v-else-if="baocaoDieuChuyenData.length === 0" class="bg-white">
                    <td colspan="9" class="py-8 text-center text-slate-500">Không có dữ liệu điều chuyển nào trong khoảng thời gian này.</td>
                  </tr>
                  <template v-else v-for="lenh in baocaoDieuChuyenData" :key="lenh.id">
                    <tr v-for="(ct, idx) in lenh.chiTiets" :key="ct.id" class="hover:bg-blue-50/50 transition-colors">
                      <td v-if="idx === 0" :rowspan="lenh.chiTiets.length" class="py-3 px-4 border-r border-slate-200 font-bold text-slate-800 align-top">
                        {{ lenh.maLenh }}
                      </td>
                      <td v-if="idx === 0" :rowspan="lenh.chiTiets.length" class="py-3 px-4 border-r border-slate-200 text-slate-600 align-top">
                        {{ formatDate(lenh.thoiGianHoanThanh, true) }}
                      </td>
                      <td v-if="idx === 0" :rowspan="lenh.chiTiets.length" class="py-3 px-4 border-r border-slate-200 text-slate-600 align-top">
                        {{ lenh.nguoiHoanThanh || '-' }}
                      </td>
                      <td class="py-2 px-4 border-r border-slate-100">{{ ct.maSanPham }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 whitespace-normal min-w-[200px]">{{ ct.tenSanPham }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 font-bold text-amber-600 text-center">{{ ct.viTriDi }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 font-bold text-emerald-600 text-center">{{ ct.viTriDen }}</td>
                      <td class="py-2 px-4 border-r border-slate-100 text-right">{{ ct.soLuongChan }}</td>
                      <td class="py-2 px-4 text-right">{{ ct.soLuongLe }}</td>
                    </tr>
                  </template>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Báo Cáo Cập Nhật Kho View -->
          <div v-else-if="activeReport === 'capnhatkho'" class="flex flex-col h-full overflow-hidden">
            <div class="px-6 py-5 border-b border-slate-200 bg-slate-50 flex flex-col lg:flex-row justify-between items-start lg:items-center gap-4">
              <div class="flex items-center gap-4">
                <button @click="closeReport" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors" title="Quay lại danh mục báo cáo">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
                </button>
                <div>
                  <h2 class="text-xl font-bold text-slate-800">Báo cáo cập nhật kho</h2>
                  <p class="text-sm text-slate-500 mt-1">
                    Đối chiếu hậu kiểm tồn kho 100% từ server &amp; lịch sử cập nhật
                    <span class="font-bold text-cyan-600 ml-2" v-if="khohangInfo">Mã Kho: {{ khohangInfo.name }}</span>
                  </p>
                </div>
              </div>

              <div class="flex flex-wrap items-center gap-3">
                <div class="flex flex-wrap items-center gap-3 bg-slate-100 p-1.5 rounded-lg border border-slate-200">
                  <div class="flex items-center gap-2">
                    <span class="text-xs font-semibold text-slate-500">Từ ngày:</span>
                    <input type="date" v-model="capNhatKhoFromDate" class="border border-slate-300 rounded px-2 py-1 text-sm focus:outline-none focus:ring-1 focus:ring-cyan-500 bg-white">
                  </div>
                  <div class="flex items-center gap-2">
                    <span class="text-xs font-semibold text-slate-500">Đến ngày:</span>
                    <input type="date" v-model="capNhatKhoToDate" class="border border-slate-300 rounded px-2 py-1 text-sm focus:outline-none focus:ring-1 focus:ring-cyan-500 bg-white">
                  </div>
                  <select v-model="capNhatKhoStatusFilter" class="border border-slate-300 rounded px-2 py-1 text-sm focus:outline-none focus:ring-1 focus:ring-cyan-500 bg-white text-slate-700 font-medium">
                    <option value="all">Tất cả trạng thái</option>
                    <option value="error">Chỉ phiếu lỗi / lệch</option>
                    <option value="ok">Chỉ phiếu khớp 100%</option>
                  </select>
                  <button @click="fetchBaocaoCapNhatKho" class="px-4 py-1.5 bg-cyan-600 hover:bg-cyan-700 text-white rounded text-sm font-bold transition-colors shadow-sm">
                    Thực hiện
                  </button>
                </div>
                <button @click="exportBaocaoCapNhatKhoExcel" :disabled="filteredCapNhatKhoItems.length === 0" class="px-4 py-2 bg-emerald-50 text-emerald-600 hover:bg-emerald-100 disabled:opacity-50 disabled:cursor-not-allowed transition-colors border border-emerald-200 rounded-lg shadow-sm flex items-center gap-2 font-medium">
                  <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
                  Kết xuất Excel
                </button>
              </div>
            </div>

            <!-- KPI Summary + Sub-tabs -->
            <div class="px-6 pt-3 border-b border-slate-200 bg-white flex flex-wrap items-center justify-between gap-4 shrink-0">
              <div class="flex space-x-6">
                <button @click="activeBaocaoCapNhatKhoTab = 'phieu'" :class="activeBaocaoCapNhatKhoTab === 'phieu' ? 'border-b-2 border-cyan-600 text-cyan-700 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2 flex items-center gap-2 transition-colors text-sm">
                  Danh sách phiếu cập nhật kho
                  <span class="bg-slate-100 text-slate-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoCapNhatKhoSummary.totalCount }}</span>
                </button>
                <button @click="activeBaocaoCapNhatKhoTab = 'lichsu'" :class="activeBaocaoCapNhatKhoTab === 'lichsu' ? 'border-b-2 border-cyan-600 text-cyan-700 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2 flex items-center gap-2 transition-colors text-sm">
                  Lịch sử cập nhật tồn kho
                  <span class="bg-slate-100 text-slate-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ baocaoCapNhatKhoHistories.length }}</span>
                </button>
              </div>

              <div class="flex items-center gap-2 pb-2 text-xs font-semibold">
                <button @click="capNhatKhoStatusFilter = 'ok'; activeBaocaoCapNhatKhoTab = 'phieu'" class="px-2.5 py-1 rounded-full bg-emerald-50 text-emerald-700 border border-emerald-200 hover:bg-emerald-100 transition-colors">
                  ✓ Khớp 100%: {{ baocaoCapNhatKhoSummary.verifiedCount }}
                </button>
                <button @click="capNhatKhoStatusFilter = 'error'; activeBaocaoCapNhatKhoTab = 'phieu'" class="px-2.5 py-1 rounded-full bg-red-50 text-red-700 border border-red-200 hover:bg-red-100 transition-colors">
                  ⚠ Lỗi / Lệch: {{ baocaoCapNhatKhoSummary.errorOrMismatchCount }}
                </button>
              </div>
            </div>

            <!-- Tab 1: Danh sách phiếu cập nhật kho -->
            <div v-if="activeBaocaoCapNhatKhoTab === 'phieu'" class="flex-1 overflow-auto custom-scrollbar p-0">
              <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
                <thead class="bg-slate-100 sticky top-0 z-10 shadow-sm">
                  <tr>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">ID</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">THỜI GIAN</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">LOẠI PHIẾU</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">CHỨNG TỪ</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">MÃ SP / TÊN SP</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">VỊ TRÍ</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">TỒN TRƯỚC</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SL ĐỔI</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">KỲ VỌNG</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SAU UPDATE</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">LỆCH SO VỚI PHIẾU</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">STATUS UPDATE</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">CHECK STATUS</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">NGƯỜI THAO TÁC</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-slate-200 text-center">THAO TÁC</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-slate-100 bg-white">
                  <tr v-if="baocaoCapNhatKhoLoading" class="bg-white">
                    <td colspan="15" class="py-8 text-center text-slate-500">Đang tải &amp; đối chiếu dữ liệu từ server...</td>
                  </tr>
                  <tr v-else-if="filteredCapNhatKhoItems.length === 0" class="bg-white">
                    <td colspan="15" class="py-8 text-center text-slate-500">Không có phiếu cập nhật kho nào trong khoảng thời gian này.</td>
                  </tr>
                  <tr v-for="item in filteredCapNhatKhoItems" :key="item.id" :class="item.canReupdate ? 'bg-red-50/40 hover:bg-red-50/70' : 'hover:bg-slate-50'" class="transition-colors">
                    <td class="py-2.5 px-3 border-r border-slate-100 font-bold text-slate-700">#{{ item.id }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-slate-600 text-xs">{{ formatDate(item.thoiGian, true) }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100">
                      <div class="font-bold text-xs" :class="item.loaiPhatSinh === 'Nhập' ? 'text-emerald-700' : item.loaiPhatSinh === 'Xuất' ? 'text-blue-700' : 'text-amber-700'">{{ item.loaiPhatSinh }}</div>
                      <div v-if="item.loaiNhapXuat" class="text-[11px] text-slate-500">{{ item.loaiNhapXuat }}</div>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-xs font-medium text-slate-700">{{ item.soChungTu || '-' }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100">
                      <div class="font-bold text-slate-800">{{ item.maSanPham }}</div>
                      <div class="text-xs text-slate-500 max-w-[180px] truncate" :title="item.tenSanPham">{{ item.tenSanPham }}</div>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-center font-bold text-slate-700">{{ item.viTri }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right text-slate-600">
                      {{ item.tonKhoTruocUpdate !== null && item.tonKhoTruocUpdate !== undefined ? item.tonKhoTruocUpdate.toLocaleString('vi-VN') : '-' }}
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right font-bold" :class="item.soLuongThayDoi >= 0 ? 'text-emerald-600' : 'text-red-600'">
                      {{ item.soLuongThayDoi > 0 ? `+${item.soLuongThayDoi.toLocaleString('vi-VN')}` : (item.soLuongThayDoi || 0).toLocaleString('vi-VN') }}
                      <span class="text-[10px] font-normal text-slate-400 block">{{ item.donViTinh }}</span>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right text-slate-700 font-medium">
                      {{ item.tonKhoKyVong !== null && item.tonKhoKyVong !== undefined ? item.tonKhoKyVong.toLocaleString('vi-VN') : '-' }}
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right font-bold text-slate-900">
                      {{ item.tonKhoSauUpdate !== null && item.tonKhoSauUpdate !== undefined ? item.tonKhoSauUpdate.toLocaleString('vi-VN') : '-' }}
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right" :title="item.updateTonKhoNote || `Tồn hiện tại DB: ${item.tonKhoHienTaiThucTe} | Lý thuyết sổ cái: ${item.tonKhoLyThuyet}`">
                      <span v-if="item.lechSoVoiPhieu === 0 && item.lechTonKhoHienTai === 0" class="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-bold bg-emerald-100 text-emerald-700">0 (Khớp)</span>
                      <div v-else class="flex flex-col items-end">
                        <span class="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-bold bg-red-100 text-red-700">
                          {{ item.lechSoVoiPhieu > 0 ? `+${item.lechSoVoiPhieu.toLocaleString('vi-VN')}` : item.lechSoVoiPhieu.toLocaleString('vi-VN') }}
                        </span>
                        <span v-if="item.lechTonKhoHienTai !== 0" class="text-[10px] text-red-600 mt-0.5">
                          DB: {{ item.tonKhoHienTaiThucTe }} / Chuẩn: {{ item.tonKhoLyThuyet }}
                        </span>
                      </div>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                      <span :class="getUpdateStatusBadgeClass(item.statusUpdateTonKho)" class="px-2 py-0.5 rounded-full text-xs font-bold">
                        {{ item.statusUpdateTonKho }}
                      </span>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                      <span :class="getCheckStatusBadgeClass(item.checkStatus)" class="px-2 py-0.5 rounded-full text-xs font-bold">
                        {{ item.checkStatus === 'Matched' ? '✓ Matched' : item.checkStatus }}
                      </span>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-xs text-slate-600">{{ item.tenNhanVien || item.user || '-' }}</td>
                    <td class="py-2.5 px-3 text-center">
                      <div class="flex items-center justify-center gap-1.5">
                        <button @click="openCapNhatKhoHistory(item)" class="px-2.5 py-1 bg-white border border-slate-300 text-slate-700 hover:bg-slate-100 rounded text-xs font-semibold transition-colors" :title="`Xem ${item.historyCount} bản ghi lịch sử`">
                          Lịch sử<span v-if="item.historyCount > 0" class="ml-1 text-slate-500">({{ item.historyCount }})</span>
                        </button>
                        <button v-if="item.canReupdate" @click="reupdatePhatSinh(item)" :disabled="reupdatingPhatSinhId === item.id" class="px-3 py-1 bg-red-600 hover:bg-red-700 disabled:opacity-50 text-white rounded text-xs font-bold shadow-sm transition-colors flex items-center gap-1">
                          <svg v-if="reupdatingPhatSinhId === item.id" class="animate-spin h-3.5 w-3.5 text-white" fill="none" viewBox="0 0 24 24"><circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle><path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"></path></svg>
                          <span>{{ reupdatingPhatSinhId === item.id ? 'Đang chạy...' : 'Reupdate' }}</span>
                        </button>
                      </div>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>

            <!-- Tab 2: Lịch sử cập nhật tồn kho -->
            <div v-else class="flex-1 overflow-auto custom-scrollbar p-0">
              <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
                <thead class="bg-slate-100 sticky top-0 z-10 shadow-sm">
                  <tr>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">THỜI GIAN</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">PHIẾU PS</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">HÀNH ĐỘNG</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">LOẠI / CHỨNG TỪ</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">MÃ SP / VỊ TRÍ</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">TRƯỚC</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SL ĐỔI</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">KỲ VỌNG</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">SAU</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-right">LỆCH</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200 text-center">TRẠNG THÁI</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">NGƯỜI THỰC HIỆN</th>
                    <th class="py-3 px-3 font-semibold text-slate-700 border-b border-slate-200">GHI CHÚ / LỖI</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-slate-100 bg-white">
                  <tr v-if="baocaoCapNhatKhoLoading">
                    <td colspan="13" class="py-8 text-center text-slate-500">Đang tải lịch sử...</td>
                  </tr>
                  <tr v-else-if="baocaoCapNhatKhoHistories.length === 0">
                    <td colspan="13" class="py-8 text-center text-slate-500">Chưa có lịch sử cập nhật tồn kho trong khoảng thời gian này.</td>
                  </tr>
                  <tr v-for="h in baocaoCapNhatKhoHistories" :key="h.id" class="hover:bg-slate-50 transition-colors">
                    <td class="py-2.5 px-3 border-r border-slate-100 text-xs text-slate-600">{{ formatDate(h.thoiGian, true) }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 font-bold text-slate-700">#{{ h.phatSinhSanPhamId }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                      <span :class="h.actionType === 'Reupdate' ? 'bg-amber-100 text-amber-800' : 'bg-blue-100 text-blue-700'" class="px-2 py-0.5 rounded-full text-xs font-bold">{{ h.actionType }}</span>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-xs">
                      <div class="font-bold text-slate-700">{{ h.loaiPhatSinh }}</div>
                      <div class="text-slate-500">{{ h.soChungTu || '-' }}</div>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-xs">
                      <span class="font-bold text-slate-800">{{ h.maSanPham }}</span>
                      <span class="ml-1.5 px-1.5 py-0.5 bg-slate-100 rounded font-bold text-slate-700">{{ h.viTri }}</span>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right text-slate-600">{{ h.tonKhoTruocUpdate.toLocaleString('vi-VN') }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right font-bold" :class="h.soLuongThayDoi >= 0 ? 'text-emerald-600' : 'text-red-600'">
                      {{ h.soLuongThayDoi > 0 ? `+${h.soLuongThayDoi.toLocaleString('vi-VN')}` : h.soLuongThayDoi.toLocaleString('vi-VN') }}
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right text-slate-700">{{ h.tonKhoKyVong.toLocaleString('vi-VN') }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right font-bold text-slate-900">{{ h.tonKhoSauUpdate.toLocaleString('vi-VN') }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-right font-bold" :class="h.chenhLech === 0 ? 'text-emerald-600' : 'text-red-600'">{{ h.chenhLech }}</td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                      <span :class="getCheckStatusBadgeClass(h.checkStatus)" class="px-2 py-0.5 rounded-full text-xs font-bold">
                        {{ h.statusUpdateTonKho }} / {{ h.checkStatus }}
                      </span>
                    </td>
                    <td class="py-2.5 px-3 border-r border-slate-100 text-xs text-slate-600">{{ h.nguoiThucHien || '-' }}</td>
                    <td class="py-2.5 px-3 text-xs text-slate-600 whitespace-normal max-w-[260px]">{{ h.errorMessage || 'Khớp 100%' }}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Báo Cáo DOD View -->
          <DodReport
            v-else-if="activeReport === 'dod'"
            :khohang-id="khohangInfo?.id"
            :khohang-name="khohangInfo?.name"
            :operator-name="nhanvienInfo?.tnv"
            @close="closeReport"
          />
        </div>
        </main>
      </div>
    </div>

    <!-- Modal Lịch sử cập nhật tồn kho của 1 phiếu phát sinh -->
    <div v-if="showCapNhatKhoHistoryModal" class="fixed inset-0 z-[60] flex items-center justify-center bg-black bg-opacity-50 p-4">
      <div class="bg-white rounded-xl w-full max-w-5xl shadow-xl flex flex-col max-h-[85vh] overflow-hidden">
        <div class="px-6 py-4 border-b border-slate-200 flex justify-between items-center bg-slate-50">
          <div>
            <h3 class="text-lg font-bold text-slate-800">Lịch sử cập nhật tồn kho - Phiếu #{{ selectedCapNhatKhoItem?.id }}</h3>
            <p class="text-xs text-slate-500 mt-0.5">
              Mã SP: <strong class="text-slate-700">{{ selectedCapNhatKhoItem?.maSanPham }}</strong>
              • Vị trí: <strong class="text-slate-700">{{ selectedCapNhatKhoItem?.viTri }}</strong>
              • Chứng từ: <strong class="text-slate-700">{{ selectedCapNhatKhoItem?.soChungTu || '-' }}</strong>
            </p>
          </div>
          <button @click="showCapNhatKhoHistoryModal = false" class="text-slate-400 hover:text-slate-600 p-1.5 rounded-full hover:bg-slate-200 transition-colors">
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        <div class="p-4 overflow-auto flex-1">
          <div v-if="selectedCapNhatKhoItem?.updateTonKhoNote" class="mb-4 p-3 rounded-lg text-xs border" :class="selectedCapNhatKhoItem?.canReupdate ? 'bg-red-50 border-red-200 text-red-700' : 'bg-emerald-50 border-emerald-200 text-emerald-700'">
            <strong>Ghi chú hậu kiểm server:</strong> {{ selectedCapNhatKhoItem.updateTonKhoNote }}
          </div>
          <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
            <thead class="bg-slate-100">
              <tr>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700">Thời gian</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-center">Hành động</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-right">Tồn trước</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-right">SL đổi</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-right">Kỳ vọng</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-right">Sau update</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-right">Lệch</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700 text-center">Trạng thái</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700">Người thực hiện</th>
                <th class="py-2 px-3 border-b border-slate-200 font-semibold text-slate-700">Chi tiết</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-if="loadingSelectedHistory">
                <td colspan="10" class="py-6 text-center text-slate-500">Đang tải lịch sử...</td>
              </tr>
              <tr v-else-if="selectedCapNhatKhoHistories.length === 0">
                <td colspan="10" class="py-6 text-center text-slate-500">Phiếu này chưa có bản ghi lịch sử (có thể là phiếu cũ trước khi bật tính năng hậu kiểm).</td>
              </tr>
              <tr v-for="h in selectedCapNhatKhoHistories" :key="h.id">
                <td class="py-2 px-3 text-xs text-slate-600">{{ formatDate(h.thoiGian, true) }}</td>
                <td class="py-2 px-3 text-center">
                  <span :class="h.actionType === 'Reupdate' ? 'bg-amber-100 text-amber-800' : 'bg-blue-100 text-blue-700'" class="px-2 py-0.5 rounded-full text-xs font-bold">{{ h.actionType }}</span>
                </td>
                <td class="py-2 px-3 text-right text-slate-600">{{ h.tonKhoTruocUpdate }}</td>
                <td class="py-2 px-3 text-right font-bold" :class="h.soLuongThayDoi >= 0 ? 'text-emerald-600' : 'text-red-600'">{{ h.soLuongThayDoi > 0 ? `+${h.soLuongThayDoi}` : h.soLuongThayDoi }}</td>
                <td class="py-2 px-3 text-right">{{ h.tonKhoKyVong }}</td>
                <td class="py-2 px-3 text-right font-bold">{{ h.tonKhoSauUpdate }}</td>
                <td class="py-2 px-3 text-right font-bold" :class="h.chenhLech === 0 ? 'text-emerald-600' : 'text-red-600'">{{ h.chenhLech }}</td>
                <td class="py-2 px-3 text-center">
                  <span :class="getCheckStatusBadgeClass(h.checkStatus)" class="px-2 py-0.5 rounded-full text-xs font-bold">{{ h.statusUpdateTonKho }} / {{ h.checkStatus }}</span>
                </td>
                <td class="py-2 px-3 text-xs text-slate-600">{{ h.nguoiThucHien || '-' }}</td>
                <td class="py-2 px-3 text-xs text-slate-600 whitespace-normal max-w-[240px]">{{ h.errorMessage || 'Khớp 100%' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="px-6 py-3 border-t border-slate-200 bg-slate-50 flex justify-end gap-2">
          <button v-if="selectedCapNhatKhoItem?.canReupdate" @click="reupdatePhatSinh(selectedCapNhatKhoItem)" :disabled="reupdatingPhatSinhId === selectedCapNhatKhoItem?.id" class="px-4 py-2 bg-red-600 hover:bg-red-700 text-white font-bold rounded-lg text-sm transition-colors">
            Reupdate ngay
          </button>
          <button @click="showCapNhatKhoHistoryModal = false" class="px-4 py-2 bg-white border border-slate-300 text-slate-700 font-medium rounded-lg hover:bg-slate-100 text-sm">Đóng</button>
        </div>
      </div>
    </div>

    <!-- Modal Chi Tiết Phiếu Đếm Kho -->
    <div v-if="selectedDemKhoReport" class="fixed inset-0 z-[60] flex items-center justify-center bg-black bg-opacity-50">
      <div class="bg-white rounded-xl w-full max-w-5xl shadow-xl flex flex-col max-h-[90vh]">
        <div class="px-6 py-4 border-b border-slate-100 flex justify-between items-center bg-slate-50 rounded-t-xl">
          <div>
            <h3 class="text-lg font-bold text-slate-800">Chi tiết phiếu đếm kho #{{ selectedDemKhoReport.id }}</h3>
            <div class="flex items-center gap-3 text-sm text-slate-500 mt-1">
              <span>Vị trí: <strong class="text-slate-700">{{ selectedDemKhoReport.viTri }}</strong></span>
              <span>•</span>
              <span>Người đếm: <strong>{{ selectedDemKhoReport.nguoiDem }}</strong></span>
              <span>•</span>
              <span>Thời gian: {{ formatDate(selectedDemKhoReport.thoiGianTao, true) }}</span>
            </div>
          </div>
          <button @click="closeDemKhoReportDetail" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors">
            <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        
        <div class="p-6 overflow-y-auto flex-1 custom-scrollbar">
          <table class="w-full text-left border-collapse text-sm">
            <thead class="bg-slate-100 sticky top-0 shadow-sm">
              <tr>
                <th class="py-2 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">Mã SP</th>
                <th class="py-2 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">Tên SP</th>
                <th class="py-2 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">NSX</th>
                <th class="py-2 px-3 font-semibold text-slate-700 border-b border-r border-slate-200">HSD</th>
                <th class="py-2 px-3 font-semibold text-blue-700 border-b border-r border-blue-200 bg-blue-50 text-center" colspan="2">HIỆN TẠI</th>
                <th class="py-2 px-3 font-semibold text-amber-700 border-b border-r border-amber-200 bg-amber-50 text-center" colspan="2">SỐ ĐẾM</th>
                <th class="py-2 px-3 font-semibold text-red-700 border-b border-slate-200 bg-red-50 text-center" colspan="2">CHÊNH LỆCH</th>
              </tr>
              <tr>
                <th class="py-2 px-3 border-b border-r border-slate-200"></th>
                <th class="py-2 px-3 border-b border-r border-slate-200"></th>
                <th class="py-2 px-3 border-b border-r border-slate-200"></th>
                <th class="py-2 px-3 border-b border-r border-slate-200"></th>
                <th class="py-2 px-2 text-xs text-center border-b border-r border-blue-200 bg-blue-50/50">Pallet</th>
                <th class="py-2 px-2 text-xs text-center border-b border-r border-blue-200 bg-blue-50/50">Lẻ</th>
                <th class="py-2 px-2 text-xs text-center border-b border-r border-amber-200 bg-amber-50/50">Pallet</th>
                <th class="py-2 px-2 text-xs text-center border-b border-r border-amber-200 bg-amber-50/50">Lẻ</th>
                <th class="py-2 px-2 text-xs text-center border-b border-r border-red-200 bg-red-50/50">Pallet</th>
                <th class="py-2 px-2 text-xs text-center border-b border-slate-200 bg-red-50/50">Lẻ</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="ct in selectedDemKhoReport.chiTiets" :key="ct.id" class="border-b border-slate-100 hover:bg-slate-50 transition-colors">
                <td class="py-2 px-3 border-r border-slate-100 font-medium">{{ ct.maSanPham }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-xs">{{ ct.tenSanPham }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-xs">{{ ct.ngaySanXuat ? new Date(ct.ngaySanXuat).toLocaleDateString('vi-VN') : '' }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-xs">{{ ct.hanSuDung ? new Date(ct.hanSuDung).toLocaleDateString('vi-VN') : '' }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-center bg-blue-50/10">{{ ct.tonHienTaiChan }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-center bg-blue-50/10">{{ ct.tonHienTaiLe }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-center bg-amber-50/20 font-bold">{{ ct.soDemChan }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-center bg-amber-50/20 font-bold">{{ ct.soDemLe }}</td>
                <td class="py-2 px-3 border-r border-slate-100 text-center bg-red-50/30" :class="ct.chenhLechChan !== 0 ? 'text-red-600 font-bold' : 'text-slate-400'">{{ ct.chenhLechChan }}</td>
                <td class="py-2 px-3 text-center bg-red-50/30" :class="ct.chenhLechLe !== 0 ? 'text-red-600 font-bold' : 'text-slate-400'">{{ ct.chenhLechLe }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        
        <div class="px-6 py-4 border-t border-slate-200 bg-slate-50 flex justify-end gap-3 rounded-b-xl">
          <button @click="closeDemKhoReportDetail" class="px-5 py-2.5 bg-white border border-slate-300 text-slate-700 font-bold rounded-lg hover:bg-slate-50 transition-colors shadow-sm">Đóng</button>
          <template v-if="selectedDemKhoReport.trangThai === 'Chờ duyệt'">
            <button @click="khongDuyetDemKho(selectedDemKhoReport.id)" class="px-5 py-2.5 bg-red-50 text-red-600 font-bold rounded-lg hover:bg-red-100 border border-red-200 transition-colors shadow-sm">Không Duyệt</button>
            <button @click="duyetDemKho(selectedDemKhoReport.id)" class="px-5 py-2.5 bg-blue-600 text-white font-bold rounded-lg hover:bg-blue-700 transition-colors shadow-sm">Duyệt Phiếu</button>
          </template>
        </div>
      </div>
    </div>

    <!-- Modal 1: Chi tiết xuất kho (Shipment & STO) -->
    <div v-if="showXuatKhoModal" class="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-50">
      <div class="bg-white rounded-xl w-full max-w-lg shadow-xl overflow-hidden flex flex-col max-h-[90vh]">
        <div class="px-6 py-4 border-b border-slate-100 flex justify-between items-center bg-slate-50">
          <h3 class="text-lg font-bold text-slate-800">Chi tiết xe xuất: {{ selectedXuatKhoXe?.bienSo }}</h3>
          <button @click="closeXuatKhoModal" class="text-slate-400 hover:text-slate-600">
            <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        
        <div class="p-6 overflow-y-auto">
          <div class="mb-6">
            <div class="flex justify-between items-center mb-3 border-b pb-2">
              <h4 class="font-semibold text-slate-700">Chứng từ <span class="text-xs text-slate-400 font-normal">(Nhấn để chọn xuất kho)</span></h4>
              <button @click="rejectXuatKho" class="px-3 py-1.5 bg-red-600 text-white border border-transparent rounded-lg hover:bg-red-700 font-bold shadow-sm flex items-center text-sm">
                Hủy yêu cầu
              </button>
            </div>
            <div v-if="Object.keys(getChungTusForMenu(selectedXuatKhoXe?.chungTus, 'xuat')).length" class="space-y-6">
              <div v-for="(docs, type) in getChungTusForMenu(selectedXuatKhoXe.chungTus, 'xuat')" :key="type" class="space-y-2">
                <h5 class="text-sm font-semibold text-slate-500 uppercase tracking-wide">{{ type }}</h5>
                <div v-for="ct in docs" :key="`${type}-${ct}`" class="flex flex-col gap-2">
                  <div @click="openXuatKhoShipmentModal(ct, type)" class="p-3 bg-blue-50 text-blue-800 rounded-lg font-medium border border-blue-100 cursor-pointer hover:bg-blue-100 transition-colors flex justify-between items-center group shadow-sm">
                    <div class="flex items-center gap-2">
                      <span v-if="getDocTypeLabel(selectedXuatKhoXe, ct)" class="text-[10px] uppercase font-bold px-1.5 py-0.5 rounded bg-blue-100 text-blue-600 border border-blue-200 leading-none flex items-center">{{ getDocTypeLabel(selectedXuatKhoXe, ct) }}</span>
                      <span>{{ ct }}</span>
                    </div>
                    <div class="flex items-center gap-2">
                      <span class="text-xs bg-white px-2 py-1 rounded text-blue-600 border border-blue-200 shadow-sm" v-if="draftLoadTickets[ct]?.length">{{ draftLoadTickets[ct].length }} mục đã chọn</span>
                      <svg class="w-5 h-5 text-blue-400 group-hover:text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
                    </div>
                  </div>
                  <!-- Draft items list -->
                  <div v-if="draftLoadTickets[ct]?.length" class="pl-4 border-l-2 border-blue-200 space-y-1">
                    <div v-for="item in draftLoadTickets[ct]" :key="item.id" class="bg-slate-50 text-xs px-3 py-2 rounded border border-slate-200 text-slate-700">
                      <span class="font-bold text-blue-700">{{ item.maHang }}</span> - {{ item.tenSanPham }}
                      <span class="text-slate-500 ml-2">(Vị trí: <span class="font-bold text-slate-700">{{ item.viTri }}</span>)</span>
                      <span class="ml-2 font-medium text-emerald-600">SL: {{ item.xuatSoLuong }} {{ item.donViTinh }} <span class="text-slate-500 font-normal">({{ item.xuatChan }} chẵn / {{ item.xuatLe }} lẻ)</span></span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
            <div v-else class="text-slate-500 italic text-sm">Không có chứng từ xuất hàng</div>
          </div>
          

        </div>
        
        <div class="px-6 py-4 border-t border-slate-100 flex justify-end bg-slate-50 gap-3">
          <button @click="closeXuatKhoModal" class="px-4 py-2 bg-white border border-slate-300 rounded-lg text-slate-700 hover:bg-slate-50 font-medium">Đóng</button>
          <button @click="submitFinalXuatKho" class="px-4 py-2 bg-blue-600 text-white border border-transparent rounded-lg hover:bg-blue-700 font-bold shadow-sm flex items-center gap-2">
             <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"></path></svg>
             Hoàn tất Xuất hàng
          </button>
        </div>
      </div>
    </div>

    <!-- Modal 2: Chọn sản phẩm và vị trí xuất kho -->
    <div v-if="showXuatKhoSTOModal" class="fixed inset-0 z-[60] flex items-center justify-center bg-black bg-opacity-50">
      <div class="bg-white rounded-xl w-full max-w-4xl shadow-xl overflow-hidden flex flex-col max-h-[90vh]">
        <div class="px-6 py-4 border-b border-slate-100 flex justify-between items-center bg-slate-50">
          <h3 class="text-lg font-bold text-slate-800">{{ currentLoaiNhapXuat === 'Nhập vỏ' ? 'Nhập vỏ' : 'Xuất kho' }} {{ selectedXuatKhoType }}: {{ selectedXuatKhoDoc }}</h3>
          <button @click="closeXuatKhoSTOModal" class="text-slate-400 hover:text-slate-600">
            <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        
        <div class="px-6 pt-4 border-b border-slate-200 bg-white">
          <div class="flex space-x-6">
            <button @click="xuatKhoActiveTab = 'xuatKho'" :class="xuatKhoActiveTab === 'xuatKho' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2">{{ currentLoaiNhapXuat === 'Nhập vỏ' ? 'Nhập vỏ' : 'Xuất kho' }}</button>
            <button @click="xuatKhoActiveTab = 'danhSach'" :class="xuatKhoActiveTab === 'danhSach' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2 flex items-center gap-2">
              {{ currentLoaiNhapXuat === 'Nhập vỏ' ? 'Chi tiết nhập vỏ' : 'Chi tiết phiếu xuất' }}
              <span v-if="draftLoadTickets[selectedXuatKhoDoc]?.length" class="bg-blue-100 text-blue-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ draftLoadTickets[selectedXuatKhoDoc].length }}</span>
            </button>
          </div>
        </div>
        
        <div class="p-6 overflow-y-auto flex-1 flex flex-col bg-slate-50/50">
          <!-- Tab 1: Xuất kho -->
          <div v-show="xuatKhoActiveTab === 'xuatKho'" class="flex flex-col gap-6 flex-1">
            <!-- Chọn sản phẩm -->
            <div class="bg-white p-5 rounded-xl border border-slate-200 shadow-sm flex flex-col md:flex-row gap-4 items-start relative z-10">
              <div class="w-full md:w-1/3 relative">
                <label class="block text-sm font-semibold text-slate-700 mb-2">{{ currentLoaiNhapXuat === 'Nhập vỏ' ? 'Mã Vỏ' : 'Mã Sản Phẩm' }}</label>
                <input :value="xuatKhoSearchQuery" 
                       @input="onXuatKhoProductInput"
                       @focus="showXuatKhoProductDropdown = true" 
                       @blur="handleXuatKhoProductBlur" 
                       @keydown.down.prevent="onXuatKhoArrowDown"
                       @keydown.up.prevent="onXuatKhoArrowUp"
                       @keydown.enter="onXuatKhoEnter"
                       type="text" placeholder="Nhập mã..." class="w-full border border-slate-300 rounded-lg px-3 py-2 shadow-sm focus:border-blue-500 focus:ring-blue-500 bg-slate-50 outline-none font-bold" autocomplete="off" />
                
                <!-- Dropdown -->
                <div v-if="showXuatKhoProductDropdown && filteredXuatKhoProducts.length > 0" ref="xuatKhoDropdownList" class="absolute z-50 w-full left-0 mt-1 bg-white border border-slate-200 rounded-lg shadow-lg max-h-60 overflow-y-auto custom-scrollbar min-w-[300px]">
                  <ul class="py-1 text-sm text-slate-700">
                    <li v-for="(sp, index) in filteredXuatKhoProducts" :key="sp.id" @mousedown.prevent="selectXuatKhoProduct(sp)" :class="['px-4 py-2.5 cursor-pointer flex justify-between items-center transition-colors', selectedXuatKhoProductIndex === index ? 'bg-blue-100' : 'hover:bg-blue-50']">
                      <span class="font-bold text-blue-700 shrink-0">{{ sp.maSanPham }}</span>
                      <span class="text-xs text-slate-500 truncate ml-2 text-right">{{ sp.tenSanPham }}</span>
                    </li>
                  </ul>
                </div>
              </div>
              
              <div class="w-full md:w-2/3 md:pt-7">
                 <div class="flex items-center justify-between gap-2 w-full min-h-[42px] border border-slate-200 rounded-lg px-4 bg-slate-50 text-slate-800 font-bold overflow-hidden">
                   <span class="truncate">{{ selectedProductForXuatKho?.tenSanPham || (currentLoaiNhapXuat === 'Nhập vỏ' ? 'Chưa chọn vỏ...' : 'Chưa chọn sản phẩm...') }}</span>
                   <span v-if="selectedProductForXuatKho" class="text-xs font-semibold text-blue-700 bg-blue-50 border border-blue-200 px-2 py-0.5 rounded whitespace-nowrap shrink-0">
                     ĐVT: {{ xuatKhoCurrentDonViTinh }} • Định lượng: {{ selectedProductForXuatKho.dinhLuong || 0 }}
                   </span>
                 </div>
              </div>
            </div>

            <!-- Kết quả Tồn Kho -->
            <div v-if="selectedProductIdForXuatKho" class="bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden flex flex-col z-0">
              <div class="p-4 border-b border-slate-100 bg-slate-50 flex justify-between items-center">
                <h4 class="font-semibold text-slate-700">Chọn vị trí và nhập số lượng xuất ({{ xuatKhoCurrentDonViTinh }})</h4>
                <button @click="fetchTonKhoLocations" class="text-sm text-blue-600 hover:text-blue-800 flex items-center font-medium">
                  <svg class="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"></path></svg>
                  Làm mới
                </button>
              </div>
              
              <div class="overflow-x-auto">
                <table class="min-w-full divide-y divide-slate-200">
                  <thead class="bg-slate-50">
                    <tr>
                      <th scope="col" class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider">Vị trí</th>
                      <th @click="handleSortTonKho('ngaySanXuat')" scope="col" class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider cursor-pointer hover:bg-slate-100 select-none">
                        NSX
                        <span v-if="sortTonKhoKey === 'ngaySanXuat'" class="ml-1">{{ sortTonKhoAsc ? '↑' : '↓' }}</span>
                      </th>
                      <th @click="handleSortTonKho('hanSuDung')" scope="col" class="px-4 py-3 text-left text-xs font-semibold text-slate-500 uppercase tracking-wider cursor-pointer hover:bg-slate-100 select-none">
                        HSD
                        <span v-if="sortTonKhoKey === 'hanSuDung'" class="ml-1">{{ sortTonKhoAsc ? '↑' : '↓' }}</span>
                      </th>
                      <th scope="col" class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider">Tồn kho ({{ xuatKhoCurrentDonViTinh }})</th>
                      <th scope="col" class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider w-44">SL Xuất ({{ xuatKhoCurrentDonViTinh }})</th>
                      <th scope="col" class="px-4 py-3 text-center text-xs font-semibold text-slate-500 uppercase tracking-wider">Quy đổi (Chẵn / Lẻ)</th>
                    </tr>
                  </thead>
                  <tbody class="bg-white divide-y divide-slate-100">
                    <tr v-if="loadingTonKho" class="bg-slate-50/50">
                      <td colspan="6" class="px-4 py-8 text-center text-slate-500">Đang tải dữ liệu...</td>
                    </tr>
                    <tr v-else-if="!tonKhoList.length" class="bg-slate-50/50">
                      <td colspan="6" class="px-4 py-8 text-center text-slate-500">Không có tồn kho khả dụng cho sản phẩm này</td>
                    </tr>
                    <tr v-for="tk in tonKhoList" :key="tk.id" class="hover:bg-slate-50 transition-colors">
                      <td class="px-4 py-3 text-sm font-medium text-slate-900">{{ tk.viTri }}</td>
                      <td class="px-4 py-3 text-sm text-slate-600">{{ tk.ngaySanXuat ? new Date(tk.ngaySanXuat).toLocaleDateString('vi-VN') : '' }}</td>
                      <td class="px-4 py-3 text-sm text-slate-600">{{ tk.hanSuDung ? new Date(tk.hanSuDung).toLocaleDateString('vi-VN') : '' }}</td>
                      <td class="px-4 py-3 text-sm text-center">
                        <div class="font-bold text-slate-800">{{ tk.tongKhaDung }}</div>
                        <div class="text-[11px] text-slate-500">{{ tk.soLuongPalletChan || 0 }} chẵn / {{ tk.soThungLe || 0 }} lẻ</div>
                      </td>
                      <td class="px-4 py-3 text-sm text-center">
                        <input type="number" v-model.number="tk.xuatSoLuong" min="0" :max="tk.tongKhaDung" class="w-full text-center border border-slate-300 rounded-md shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm py-1.5 font-bold" />
                      </td>
                      <td class="px-4 py-3 text-sm text-center text-slate-600">
                        <span v-if="tk.xuatSoLuong > 0" class="inline-flex items-center px-2 py-0.5 rounded bg-blue-50 text-blue-700 font-semibold text-xs">
                          {{ splitQuantityByDinhLuong(tk.xuatSoLuong, tk.dinhLuong || selectedProductForXuatKho?.dinhLuong).chan }} chẵn / {{ splitQuantityByDinhLuong(tk.xuatSoLuong, tk.dinhLuong || selectedProductForXuatKho?.dinhLuong).le }} lẻ
                        </span>
                        <span v-else class="text-slate-400">-</span>
                      </td>
                    </tr>
                  </tbody>
                </table>
              </div>
              
              <div v-if="tonKhoList.length > 0" class="p-4 bg-slate-50 border-t border-slate-100 flex justify-end">
                 <button @click="addDraftTicket" class="px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white font-bold rounded-lg shadow-sm transition-colors flex items-center gap-2">
                   <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
                   Thêm vào phiếu Load
                 </button>
              </div>
            </div>
          </div>

          <!-- Tab 2: Chi tiết phiếu xuất -->
          <div v-show="xuatKhoActiveTab === 'danhSach'" class="flex flex-col gap-6 flex-1">
            <!-- Bảng Phiếu Load Nháp -->
            <div class="bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden flex-1 flex flex-col z-0">
               <div class="p-4 border-b border-slate-100 bg-slate-50">
                 <h4 class="font-bold text-slate-700">Các mặt hàng đã thêm vào phiếu Load</h4>
               </div>
               <div class="overflow-x-auto flex-1 p-0">
                  <table class="min-w-full divide-y divide-slate-200">
                    <thead class="bg-slate-50 sticky top-0">
                      <tr>
                        <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">Mã SP</th>
                        <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">Tên Sản Phẩm</th>
                        <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">Vị trí</th>
                        <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase">Số lượng</th>
                        <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase">ĐVT</th>
                        <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase">Quy đổi (Chẵn / Lẻ)</th>
                        <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase w-16">Thao tác</th>
                      </tr>
                    </thead>
                    <tbody class="bg-white divide-y divide-slate-100">
                      <tr v-if="!draftLoadTickets[selectedXuatKhoDoc] || draftLoadTickets[selectedXuatKhoDoc].length === 0">
                         <td colspan="7" class="px-4 py-6 text-center text-slate-500 italic">Chưa có mặt hàng nào được chọn</td>
                      </tr>
                      <tr v-for="item in draftLoadTickets[selectedXuatKhoDoc]" :key="item.id" class="hover:bg-slate-50">
                         <td class="px-4 py-2 text-sm font-bold text-blue-700">{{ item.maHang }}</td>
                         <td class="px-4 py-2 text-sm text-slate-700 max-w-[200px] truncate">{{ item.tenSanPham }}</td>
                         <td class="px-4 py-2 text-sm font-medium text-slate-800">{{ item.viTri }}</td>
                         <td class="px-4 py-2 text-sm text-center text-slate-900 font-bold">{{ item.xuatSoLuong }}</td>
                         <td class="px-4 py-2 text-xs text-center text-slate-600 font-medium">{{ item.donViTinh }}</td>
                         <td class="px-4 py-2 text-sm text-center text-slate-600">{{ item.xuatChan }} chẵn / {{ item.xuatLe }} lẻ</td>
                         <td class="px-4 py-2 text-sm text-center">
                           <button @click="removeDraftItem(selectedXuatKhoDoc, item.id)" class="text-red-500 hover:text-red-700 p-1" title="Xóa">
                             <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                           </button>
                         </td>
                      </tr>
                    </tbody>
                  </table>
               </div>
            </div>
          </div>
        </div>
        
        <div class="px-6 py-4 border-t border-slate-100 flex justify-end bg-white">
          <button @click="closeXuatKhoSTOModal" class="px-4 py-2 bg-slate-100 border border-slate-300 rounded-lg text-slate-700 hover:bg-slate-200 font-medium">Đóng</button>
        </div>
      </div>
    </div>

    <!-- Nhập Kho Modal -->
    <div v-if="showNhapKhoModal" class="fixed inset-0 z-50 flex items-center justify-center bg-black bg-opacity-50">
      <div class="bg-white rounded-xl w-full max-w-lg shadow-xl overflow-hidden flex flex-col max-h-[90vh]">
        <div class="px-6 py-4 border-b border-slate-100 flex justify-between items-center bg-slate-50">
          <h3 class="text-lg font-bold text-slate-800">{{ nhapKhoModalMeta.modalTitle }}: {{ selectedNhapKhoXe?.bienSo }}</h3>
          <button @click="showNhapKhoModal = false" class="text-slate-400 hover:text-slate-600">
            <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        
        <div class="p-6 overflow-y-auto">
          <div>
            <div class="flex justify-between items-center mb-3 border-b pb-2">
              <h4 class="font-semibold text-slate-700">Chứng từ <span class="text-xs text-slate-400 font-normal">({{ nhapKhoModalMeta.docHint }})</span></h4>
              <button v-if="nhapKhoModalMode === 'nhap'" @click="rejectNhapKho" class="px-3 py-1.5 bg-red-600 text-white border border-transparent rounded-lg hover:bg-red-700 font-bold shadow-sm flex items-center text-sm">
                Hủy yêu cầu
              </button>
            </div>
            <div v-if="Object.keys(getChungTusForMenu(selectedNhapKhoXe?.chungTus, nhapKhoModalMode)).length" class="space-y-6">
              <div v-for="(docs, type) in getChungTusForMenu(selectedNhapKhoXe.chungTus, nhapKhoModalMode)" :key="type" class="space-y-2">
                <h5 class="text-sm font-semibold text-slate-500 uppercase tracking-wide">{{ type }}</h5>
                <div v-for="ct in docs" :key="`${type}-${ct}`" class="flex flex-col gap-2">
                  <div @click="openNhapKhoSTOModal(ct, type, false)" class="p-3 bg-emerald-50 text-emerald-800 rounded-lg font-medium border border-emerald-100 cursor-pointer hover:bg-emerald-100 transition-colors flex justify-between items-center group shadow-sm">
                    <div class="flex items-center gap-2">
                      <span v-if="getDocTypeLabel(selectedNhapKhoXe, ct)" class="text-[10px] uppercase font-bold px-1.5 py-0.5 rounded bg-emerald-100 text-emerald-600 border border-emerald-200 leading-none flex items-center">{{ getDocTypeLabel(selectedNhapKhoXe, ct) }}</span>
                      <span>{{ ct }}</span>
                    </div>
                    <div class="flex items-center gap-2">
                      <span class="text-xs bg-white px-2 py-1 rounded text-emerald-600 border border-emerald-200 shadow-sm" v-if="draftNhapKhoTickets[getNhapKhoDraftKey(selectedNhapKhoXe?.id, type, ct)]?.length">{{ draftNhapKhoTickets[getNhapKhoDraftKey(selectedNhapKhoXe?.id, type, ct)].length }} mục đã chọn</span>
                      <svg class="w-5 h-5 text-emerald-400 group-hover:text-emerald-600" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
                    </div>
                  </div>
                  <!-- Draft items list -->
                  <div v-if="draftNhapKhoTickets[getNhapKhoDraftKey(selectedNhapKhoXe?.id, type, ct)]?.length" class="pl-4 border-l-2 border-emerald-200 space-y-1">
                    <div v-for="item in draftNhapKhoTickets[getNhapKhoDraftKey(selectedNhapKhoXe?.id, type, ct)]" :key="item.id" class="bg-slate-50 text-xs px-3 py-2 rounded border border-slate-200 text-slate-700">
                      <span class="font-bold text-emerald-700">{{ item.maHang }}</span> - {{ item.tenSanPham }}
                      <span class="text-slate-500 ml-2">(Vị trí: <span class="font-bold text-slate-700">{{ item.viTri }}</span>)</span>
                      <span class="ml-2 font-medium text-emerald-600">SL: {{ item.soLuong }} {{ item.donViTinh }} <span class="text-slate-500 font-normal">({{ item.nhapChan }} chẵn / {{ item.nhapLe }} lẻ)</span></span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
            <div v-else class="text-slate-500 italic text-sm">Không có chứng từ</div>
          </div>
        </div>
        
        <div class="px-6 py-4 border-t border-slate-100 flex justify-end bg-slate-50 gap-3">
          <button @click="showNhapKhoModal = false" class="px-4 py-2 bg-white border border-slate-300 rounded-lg text-slate-700 hover:bg-slate-50 font-medium">Đóng</button>
          <button @click="submitFinalNhapKho" class="px-4 py-2 bg-emerald-600 text-white border border-transparent rounded-lg hover:bg-emerald-700 font-bold shadow-sm flex items-center gap-2">
             <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"></path></svg>
             {{ nhapKhoModalMeta.submitLabel }}
          </button>
        </div>
      </div>
    </div>

    <!-- Modal 2: Chọn sản phẩm và vị trí nhập kho -->
    <div v-if="showNhapKhoSTOModal" class="fixed inset-0 z-[60] flex items-center justify-center bg-black bg-opacity-50">
      <div class="bg-white rounded-xl w-full max-w-4xl shadow-xl overflow-hidden flex flex-col max-h-[90vh]">
        <div class="px-6 py-4 border-b border-slate-100 flex justify-between items-center bg-slate-50">
          <h3 class="text-lg font-bold text-slate-800">{{ currentLoaiNhapKho }} ({{ selectedNhapKhoType }}): {{ selectedNhapKhoDoc }}</h3>
          <button @click="showNhapKhoSTOModal = false" class="text-slate-400 hover:text-slate-600">
            <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        <div class="px-6 pt-4 border-b border-slate-200 bg-white">
          <div class="flex space-x-6">
            <button @click="nhapKhoActiveTab = 'nhapKho'" :class="nhapKhoActiveTab === 'nhapKho' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2">{{ currentLoaiNhapKho }}</button>
            <button @click="nhapKhoActiveTab = 'danhSach'" :class="nhapKhoActiveTab === 'danhSach' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'" class="pb-3 px-2 flex items-center gap-2">
              Danh sách hàng nhập
              <span v-if="draftNhapKhoTickets[currentNhapKhoDraftKey]?.length" class="bg-blue-100 text-blue-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ draftNhapKhoTickets[currentNhapKhoDraftKey].length }}</span>
            </button>
          </div>
        </div>
        
        <div class="p-6 overflow-y-auto flex-1 flex flex-col bg-slate-50/50">
          <!-- Tab 1: Nhập kho -->
          <div v-show="nhapKhoActiveTab === 'nhapKho'" class="flex flex-col gap-6">
            <!-- Chọn sản phẩm -->
            <div class="bg-white p-5 rounded-xl border border-slate-200 shadow-sm flex flex-col gap-4 relative z-10">
              
              <!-- Fields for Nhập hàng trả về -->
              <div v-if="currentLoaiNhapKho === 'Nhập hàng trả về'" class="w-full flex flex-col gap-4 relative z-20">
                <div class="w-full">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Loại trả về</label>
                  <select v-model="selectedTraVeLyDo" class="w-full border border-slate-300 rounded-lg px-3 py-2 bg-white text-slate-800 focus:border-blue-500 outline-none font-medium shadow-sm">
                    <option value="" disabled selected>Chọn lý do</option>
                    <option value="Hàng đổi 1-1">Hàng đổi 1-1</option>
                    <option value="Thu hàng Lỗi">Thu hàng Lỗi</option>
                    <option value="Hàng xuất nhầm">Hàng xuất nhầm</option>
                  </select>
                </div>
                <div class="w-full" v-if="selectedTraVeLyDo === 'Hàng đổi 1-1' || selectedTraVeLyDo === 'Thu hàng Lỗi'">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Code khách hàng</label>
                  <input v-model="selectedTraVeKhachHang" type="text" placeholder="Nhập mã khách hàng..." class="w-full border border-slate-300 rounded-lg px-3 py-2 bg-white text-slate-800 focus:border-blue-500 outline-none font-medium shadow-sm" />
                </div>
              </div>

              <!-- Product Selection -->
              <div class="w-full flex flex-col md:flex-row gap-4 items-start">
                <div class="w-full md:w-1/3 relative">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Mã Sản Phẩm</label>
              <input :value="nhapKhoSearchQuery" 
                     @input="onNhapKhoProductInput"
                     @focus="showNhapKhoProductDropdown = true" 
                     @blur="handleNhapKhoProductBlur" 
                     @keydown.down.prevent="onNhapKhoArrowDown"
                     @keydown.up.prevent="onNhapKhoArrowUp"
                     @keydown.enter="onNhapKhoEnter"
                     type="text" placeholder="Nhập mã..." class="w-full border border-slate-300 rounded-lg px-3 py-2 shadow-sm focus:border-blue-500 focus:ring-blue-500 bg-slate-50 outline-none font-bold" autocomplete="off" />
              
              <!-- Dropdown -->
              <div v-if="showNhapKhoProductDropdown && filteredNhapKhoProducts.length > 0" ref="nhapKhoDropdownList" class="absolute z-50 w-full left-0 mt-1 bg-white border border-slate-200 rounded-lg shadow-lg max-h-60 overflow-y-auto custom-scrollbar min-w-[300px]">
                <ul class="py-1 text-sm text-slate-700">
                  <li v-for="(sp, index) in filteredNhapKhoProducts" :key="sp.id" @mousedown.prevent="selectNhapKhoProduct(sp)" :class="['px-4 py-2.5 cursor-pointer flex justify-between items-center transition-colors', selectedNhapKhoProductIndex === index ? 'bg-blue-100' : 'hover:bg-blue-50']">
                    <span class="font-bold text-blue-700 shrink-0">{{ sp.maSanPham }}</span>
                    <span class="text-xs text-slate-500 truncate ml-2 text-right">{{ sp.tenSanPham }}</span>
                  </li>
                </ul>
              </div>
            </div>
            
            <div class="w-full md:w-2/3 md:pt-7">
               <div class="flex items-center justify-between gap-2 w-full min-h-[42px] border border-slate-200 rounded-lg px-4 bg-slate-50 text-slate-800 font-bold overflow-hidden">
                 <span class="truncate">{{ selectedProductForNhapKho?.tenSanPham || 'Chưa chọn sản phẩm...' }}</span>
                 <span v-if="selectedProductForNhapKho" class="text-xs font-semibold text-blue-700 bg-blue-50 border border-blue-200 px-2 py-0.5 rounded whitespace-nowrap shrink-0">
                   ĐVT: {{ nhapKhoCurrentDonViTinh }} • Định lượng: {{ selectedProductForNhapKho.dinhLuong || 0 }}
                 </span>
               </div>
                </div>
              </div>
            </div>

          <!-- Chọn vị trí Nhập Kho -->
          <div v-if="selectedProductIdForNhapKho" class="bg-white rounded-xl border border-slate-200 shadow-sm flex flex-col z-0">
            <div class="p-4 border-b border-slate-100 bg-slate-50 flex justify-between items-center">
              <h4 class="font-semibold text-slate-700">Chọn vị trí và nhập số lượng</h4>
            </div>
            
            <div class="p-6 flex flex-col gap-4">
              <div class="flex flex-col md:flex-row gap-4 items-end relative z-20">
                <div class="w-full md:w-1/2">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Vị trí</label>
                  <div class="flex gap-2">
                    <div class="flex-1 border border-slate-300 rounded-lg px-3 py-2 bg-slate-50 text-slate-800 font-bold min-h-[42px] flex items-center justify-between">
                      <span :class="selectedNhapKhoViTri ? 'text-blue-700' : 'text-slate-400 font-normal text-sm'">
                        {{ selectedNhapKhoViTri || 'Chưa chọn vị trí...' }}
                      </span>
                      <button v-if="selectedNhapKhoViTri" type="button" @click="selectedNhapKhoViTri = ''; nhapKhoViTriSearchQuery = ''" class="text-slate-400 hover:text-red-500 p-0.5" title="Xóa chọn">
                        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
                      </button>
                    </div>
                    <button @click="openLocationListModalFor('nhapkho')" type="button" class="px-4 py-2 bg-emerald-100 text-emerald-800 hover:bg-emerald-200 font-bold rounded-lg shadow-sm transition-colors flex items-center justify-center gap-1.5 h-[42px] shrink-0">
                      <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 10h16M4 14h16M4 18h16"></path></svg>
                      Danh sách
                    </button>
                  </div>
                </div>
                <div class="w-full md:w-1/2">
                  <button @click="openLayoutModalFor('nhapkho')" type="button" class="w-full px-4 py-2 bg-blue-100 text-blue-700 hover:bg-blue-200 font-bold rounded-lg shadow-sm transition-colors flex items-center justify-center gap-2 h-[42px]">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7"></path></svg>
                    Mở sơ đồ kho để chọn vị trí
                  </button>
                </div>
              </div>
              <div v-if="selectedProductForNhapKho?.loaiSanPham === 'Thành phẩm'" class="flex flex-col md:flex-row gap-4 items-end mt-2 relative z-10">
                <div class="w-full md:w-1/2">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Ngày sản xuất <span class="text-red-500">*</span></label>
                  <input type="date" v-model="nhapKhoNgaySanXuat" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-slate-800 font-bold focus:border-blue-500 focus:ring-blue-500 outline-none shadow-sm" />
                </div>
                <div class="w-full md:w-1/2">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">
                    Hạn sử dụng <span class="text-red-500">*</span>
                    <span v-if="selectedProductForNhapKho?.shelfLife > 0" class="text-xs text-blue-600 font-normal ml-1">(Shelf life: {{ selectedProductForNhapKho.shelfLife }} ngày)</span>
                  </label>
                  <input type="date" v-model="nhapKhoHanSuDung" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-slate-800 font-bold focus:border-blue-500 focus:ring-blue-500 outline-none shadow-sm" />
                </div>
              </div>
              <div class="flex flex-col md:flex-row gap-4 items-end mt-2 relative z-10">
                <div class="w-full md:w-1/3">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Số lượng ({{ nhapKhoCurrentDonViTinh }})</label>
                  <input ref="nhapKhoQuantityInput" type="number" min="0" v-model.number="nhapKhoQuantity" @keydown.enter.prevent="addNhapKhoDraftTicketFromMain" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-slate-800 font-bold focus:border-blue-500 focus:ring-blue-500 outline-none shadow-sm" />
                </div>
                <div class="w-full md:w-1/3">
                  <label class="block text-sm font-semibold text-slate-700 mb-2">Quy đổi (Định lượng: {{ selectedProductForNhapKho?.dinhLuong || 0 }})</label>
                  <div class="flex items-center justify-between w-full h-[42px] border border-slate-200 rounded-lg px-3 bg-slate-50 text-sm">
                    <span class="font-bold text-blue-700">{{ nhapKhoPreviewSplit.chan }} chẵn</span>
                    <span class="text-slate-300">|</span>
                    <span class="font-bold text-emerald-700">{{ nhapKhoPreviewSplit.le }} lẻ</span>
                  </div>
                </div>
                <div class="w-full md:w-1/3">
                  <button @click="addNhapKhoDraftTicketFromMain" class="w-full px-4 py-2 bg-blue-600 hover:bg-blue-700 text-white font-bold rounded-lg shadow-sm transition-colors flex items-center justify-center gap-2 h-[42px]">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
                    Thêm vào danh sách
                  </button>
                </div>
              </div>
            </div>
          </div>
          </div>
          
          <!-- Tab 2: Danh sách hàng nhập -->
          <div v-show="nhapKhoActiveTab === 'danhSach'" class="flex flex-col h-full gap-4">
            <!-- Bảng Phiếu cẩu hàng Nháp -->
            <div class="bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden flex-1 flex flex-col z-0">
             <div class="p-4 border-b border-slate-100 bg-slate-50">
               <h4 class="font-bold text-slate-700">Các mặt hàng đã thêm vào phiếu ({{ currentLoaiNhapKho }})</h4>
             </div>
             <div class="overflow-x-auto flex-1 p-0">
                <table class="min-w-full divide-y divide-slate-200">
                  <thead class="bg-slate-50 sticky top-0">
                    <tr>
                      <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">Mã SP</th>
                      <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">Tên Sản Phẩm</th>
                      <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">Vị trí</th>
                      <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">NSX</th>
                      <th class="px-4 py-2 text-left text-xs font-semibold text-slate-500 uppercase">HSD</th>
                      <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase">Số lượng</th>
                      <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase">ĐVT</th>
                      <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase">Quy đổi (Chẵn / Lẻ)</th>
                      <th class="px-4 py-2 text-center text-xs font-semibold text-slate-500 uppercase w-16">Thao tác</th>
                    </tr>
                  </thead>
                  <tbody class="bg-white divide-y divide-slate-100">
                    <tr v-if="!draftNhapKhoTickets[currentNhapKhoDraftKey] || draftNhapKhoTickets[currentNhapKhoDraftKey].length === 0">
                       <td colspan="9" class="px-4 py-6 text-center text-slate-500 italic">Chưa có mặt hàng nào được chọn</td>
                    </tr>
                    <tr v-for="item in draftNhapKhoTickets[currentNhapKhoDraftKey]" :key="item.id" class="hover:bg-slate-50">
                       <td class="px-4 py-2 text-sm font-bold text-blue-700">{{ item.maHang }}</td>
                       <td class="px-4 py-2 text-sm text-slate-700 max-w-[200px] truncate">{{ item.tenSanPham }}</td>
                       <td class="px-4 py-2 text-sm font-medium text-slate-800">{{ item.viTri }}</td>
                       <td class="px-4 py-2 text-sm text-slate-600">{{ item.ngaySanXuat ? new Date(item.ngaySanXuat).toLocaleDateString('vi-VN') : '' }}</td>
                       <td class="px-4 py-2 text-sm text-slate-600">{{ item.hanSuDung ? new Date(item.hanSuDung).toLocaleDateString('vi-VN') : '' }}</td>
                       <td class="px-4 py-2 text-sm text-center text-slate-900 font-bold">{{ item.soLuong }}</td>
                       <td class="px-4 py-2 text-xs text-center text-slate-600 font-medium">{{ item.donViTinh }}</td>
                       <td class="px-4 py-2 text-sm text-center text-slate-600">{{ item.nhapChan }} chẵn / {{ item.nhapLe }} lẻ</td>
                       <td class="px-4 py-2 text-sm text-center">
                         <button @click="removeNhapKhoDraftItem(currentNhapKhoDraftKey, item.id)" class="text-red-500 hover:text-red-700 p-1" title="Xóa">
                           <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                         </button>
                       </td>
                    </tr>
                  </tbody>
                </table>
             </div>
          </div>
        </div>
        </div>
        
        <div class="px-6 py-4 border-t border-slate-100 flex justify-end bg-white gap-3">
          <button @click="showNhapKhoSTOModal = false" class="px-4 py-2 bg-slate-100 border border-slate-300 rounded-lg text-slate-700 hover:bg-slate-200 font-medium">Đóng</button>
        </div>
      </div>
    </div>

    <!-- Modal Layout dành cho Nhập Kho -->
    <div v-if="showNhapKhoLayoutModal" class="fixed inset-0 z-[70] flex items-center justify-center bg-black bg-opacity-70">
      <div class="bg-white rounded-xl w-[95vw] h-[95vh] shadow-2xl flex flex-col overflow-hidden relative">
        <div class="px-6 py-3.5 border-b border-slate-200 flex flex-wrap justify-between items-center gap-3 bg-slate-50">
          <div class="flex flex-wrap items-center gap-3">
            <h3 class="text-xl font-bold text-slate-800">Chọn vị trí từ Sơ đồ kho</h3>
            <div v-if="activeLayoutModalProduct" class="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-emerald-100 border border-emerald-300 text-emerald-900 text-xs font-semibold">
              <span>SP: <b>{{ activeLayoutModalProduct.maSanPham }}</b> - {{ activeLayoutModalProduct.tenSanPham }}</span>
              <span class="px-1.5 py-0.5 rounded bg-emerald-600 text-white font-bold">
                Block Stacking: {{ activeLayoutModalProduct.blockStacking || 1 }} tầng
              </span>
            </div>
          </div>
          <div class="flex items-center gap-4">
            <div class="hidden md:flex items-center gap-3 text-xs text-slate-600">
              <span class="inline-flex items-center gap-1.5">
                <span class="w-3.5 h-3.5 rounded bg-emerald-100 border-2 border-emerald-500 inline-block"></span>
                Cùng mã SP
              </span>
              <span class="text-slate-400">|</span>
              <span>Chỉ số: <b>Sức chứa / Đang dùng / Còn lại</b> (PL)</span>
            </div>
            <button @click="showNhapKhoLayoutModal = false" class="text-slate-400 hover:text-slate-600 bg-slate-200 hover:bg-slate-300 rounded-full p-1.5 transition-colors">
              <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
            </button>
          </div>
        </div>
        
        <div class="flex-1 bg-slate-200 relative overflow-hidden flex flex-col">
          <!-- Layout container -->
          <div 
            ref="layoutContainer"
            class="flex-1 w-full h-full relative overflow-auto pb-24"
            :class="isDraggingLayout ? 'cursor-grabbing' : 'cursor-grab'"
            @mousedown="onLayoutMouseDown"
            @mousemove="onLayoutMouseMove"
            @mouseup="onLayoutMouseUp"
            @mouseleave="onLayoutMouseLeave"
          >
            <div class="relative w-[3000px] h-[3000px] bg-[url('data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAiIGhlaWdodD0iMjAiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyI+PGNpcmNsZSBjeD0iMiIgY3k9IiIgcj0iMSIgZmlsbD0iI2NiZDVlMSIvPjwvc3ZnPg==')]">
              <div 
                v-for="item in layoutItems" 
                :key="item.id"
                @click="selectLayoutViTriPreview(item)"
                @dblclick.prevent="onNhapKhoLayoutElementDblClick(item)"
                @mouseenter="onHoverLayoutModalItem(item)"
                @mouseleave="hoveredLayoutModalItem = null"
                :class="[
                  'absolute flex items-center justify-center select-none transition-shadow group',
                  (item.elementType === 'line' || item.maLocal.startsWith('LINE_')) ? 'bg-slate-800 shadow-sm border-0' : 
                  item.elementType === 'text' ? `bg-transparent text-slate-800 shadow-none border-0 ring-0 outline-none leading-none ${item.hang === 'bold' ? 'font-bold' : 'font-normal'}` : 
                  selectedLayoutViTri === item.maLocal
                    ? (getLayoutLocationStats(item, activeLayoutModalProduct).hasSameProduct ? 'bg-emerald-200 border-4 border-blue-600 shadow-xl z-10 cursor-pointer' : 'bg-blue-100 border-4 border-blue-600 shadow-xl z-10 cursor-pointer')
                    : getLayoutLocationStats(item, activeLayoutModalProduct).hasSameProduct
                      ? 'bg-emerald-100 border-2 border-emerald-500 hover:border-emerald-700 cursor-pointer shadow-md rounded hover:shadow-lg'
                      : 'bg-white border-2 border-slate-400 hover:border-blue-400 cursor-pointer shadow-md rounded hover:shadow-lg'
                ]"
                :style="{ 
                  left: item.positionX + 'px', 
                  top: item.positionY + 'px',
                  width: item.width + 'px',
                  height: item.height + 'px',
                  borderRadius: (item.borderRadius || 0) + 'px',
                  transform: `rotate(${item.rotation || 0}deg)`,
                  transformOrigin: (item.elementType === 'line' || item.maLocal.startsWith('LINE_')) ? '0% 50%' : '50% 50%',
                  fontSize: item.elementType === 'text' ? (item.height * 0.6) + 'px' : undefined,
                  zIndex: selectedLayoutViTri === item.maLocal ? 10 : 1
                }"
              >
                <!-- Content -->
                <div class="text-center w-full px-1.5 overflow-hidden" v-if="(!item.elementType && !item.maLocal.startsWith('LINE_')) || item.elementType === 'local'">
                  <div class="font-bold truncate leading-tight" :class="selectedLayoutViTri === item.maLocal ? 'text-blue-800' : (getLayoutLocationStats(item, activeLayoutModalProduct).hasSameProduct ? 'text-emerald-900' : 'text-slate-800')" :title="item.maLocal">{{ item.maLocal }}</div>
                  <div
                    v-if="getLayoutLocationStats(item, activeLayoutModalProduct).isConfigured"
                    class="text-[10px] font-bold truncate leading-tight mt-0.5"
                    :class="getLayoutLocationStats(item, activeLayoutModalProduct).remaining <= 0 ? 'text-red-600' : (getLayoutLocationStats(item, activeLayoutModalProduct).hasSameProduct ? 'text-emerald-700' : 'text-indigo-700')"
                  >
                    {{ getLayoutLocationStats(item, activeLayoutModalProduct).capacity }}/{{ getLayoutLocationStats(item, activeLayoutModalProduct).used }}/{{ getLayoutLocationStats(item, activeLayoutModalProduct).remaining }}
                  </div>
                  <div v-else-if="getLayoutLocationStats(item, activeLayoutModalProduct).used > 0" class="text-[10px] font-semibold text-amber-700 truncate leading-tight mt-0.5">
                    SD: {{ getLayoutLocationStats(item, activeLayoutModalProduct).used }} PL
                  </div>
                  <div class="text-[10px] truncate leading-tight" :class="selectedLayoutViTri === item.maLocal ? 'text-blue-600' : 'text-slate-500'" v-else-if="item.hang || item.cot">H:{{item.hang}} - C:{{item.cot}}</div>
                </div>
                <div class="w-full h-full flex items-center justify-center overflow-hidden" v-else-if="item.elementType === 'text'">
                  {{ item.maLocal }}
                </div>

                <!-- Badge số pallet còn lại khi cùng mã sản phẩm -->
                <div
                  v-if="((!item.elementType && !item.maLocal.startsWith('LINE_')) || item.elementType === 'local') && getLayoutLocationStats(item, activeLayoutModalProduct).hasSameProduct && getLayoutLocationStats(item, activeLayoutModalProduct).isConfigured"
                  class="absolute -top-2.5 -right-2 px-1.5 py-0.5 rounded-full text-[10px] font-black shadow-md pointer-events-none z-20"
                  :class="getLayoutLocationStats(item, activeLayoutModalProduct).remaining > 0 ? 'bg-emerald-600 text-white' : 'bg-red-600 text-white'"
                >
                  {{ getLayoutLocationStats(item, activeLayoutModalProduct).remaining > 0 ? '+' + getLayoutLocationStats(item, activeLayoutModalProduct).remaining : 'Đầy' }}
                </div>
              </div>

              <!-- Hover Tooltip thẳng (không xoay theo hình) cho Modal Chọn vị trí -->
              <div
                v-if="hoveredLayoutModalItem"
                class="absolute w-64 bg-gray-900 text-white text-xs rounded-lg py-2 px-3 pointer-events-none z-50 shadow-xl text-left"
                :style="getFloatingTooltipStyle(hoveredLayoutModalItem)"
              >
                <p class="font-bold text-center text-sm">{{ hoveredLayoutModalItem.maLocal }}</p>
                <p v-if="hoveredLayoutModalItem.hang || hoveredLayoutModalItem.cot" class="text-center text-[11px] text-slate-300">Dãy: {{ hoveredLayoutModalItem.hang || '-' }} | STT: {{ hoveredLayoutModalItem.cot || '-' }}</p>
                <div class="mt-1.5 pt-1.5 border-t border-gray-700 space-y-0.5 text-[11px]">
                  <p v-if="hoveredLayoutModalItem.palletWidth > 0 && hoveredLayoutModalItem.palletLength > 0" class="text-indigo-300">
                    Kích thước: R{{ hoveredLayoutModalItem.palletWidth }} × D{{ hoveredLayoutModalItem.palletLength }} (Cao: {{ getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).blockStacking }} tầng)
                  </p>
                  <p>Sức chứa pallet: <b class="text-white">{{ getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).isConfigured ? getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).capacity + ' PL' : 'Chưa cấu hình' }}</b></p>
                  <p>Sử dụng hiện tại: <b class="text-amber-300">{{ getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).used }} PL</b></p>
                  <p v-if="getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).isConfigured">
                    Sức chứa còn lại: <b :class="getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).remaining > 0 ? 'text-emerald-400' : 'text-red-400'">{{ getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).remaining }} PL</b>
                  </p>
                </div>
                <div v-if="getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).stockItems.length > 0" class="mt-1.5 pt-1.5 border-t border-gray-700 text-[10px] text-slate-300 space-y-0.5">
                  <div class="font-semibold text-slate-200">Hàng đang có:</div>
                  <div v-for="(st, sIdx) in getLayoutLocationStats(hoveredLayoutModalItem, activeLayoutModalProduct).stockItems.slice(0, 4)" :key="sIdx" class="truncate">
                    • {{ st.maHang }}: {{ st.chan }} chẵn{{ st.le > 0 ? ' / ' + st.le + ' lẻ' : '' }}
                  </div>
                </div>
              </div>
            </div>
          </div>
          
          <!-- Panel Nhập liệu dưới cùng -->
          <div class="absolute bottom-0 left-0 w-full bg-white border-t border-slate-300 shadow-[0_-4px_6px_-1px_rgba(0,0,0,0.1)] p-4 z-20 flex flex-col md:flex-row items-center justify-between gap-4">
             <div class="flex flex-wrap items-center gap-4">
               <div class="text-slate-700">
                 <span class="block text-xs font-semibold text-slate-500 uppercase">Vị trí đang chọn</span>
                 <span class="text-2xl font-black text-blue-700">{{ selectedLayoutViTri || 'Chưa chọn' }}</span>
               </div>
               <div v-if="selectedLayoutViTriStats" class="flex flex-wrap items-center gap-2 text-xs">
                 <div class="px-3 py-1.5 rounded-lg bg-slate-100 border border-slate-200">
                   <span class="text-slate-500 block">Sức chứa pallet</span>
                   <span class="font-bold text-slate-800 text-sm">{{ selectedLayoutViTriStats.isConfigured ? selectedLayoutViTriStats.capacity + ' PL' : 'Chưa cài đặt' }}</span>
                 </div>
                 <div class="px-3 py-1.5 rounded-lg bg-amber-50 border border-amber-200">
                   <span class="text-amber-700 block">Sử dụng hiện tại</span>
                   <span class="font-bold text-amber-800 text-sm">{{ selectedLayoutViTriStats.used }} PL</span>
                 </div>
                 <div class="px-3 py-1.5 rounded-lg border" :class="!selectedLayoutViTriStats.isConfigured ? 'bg-slate-50 border-slate-200' : (selectedLayoutViTriStats.remaining > 0 ? 'bg-emerald-50 border-emerald-200' : 'bg-red-50 border-red-200')">
                   <span class="block" :class="!selectedLayoutViTriStats.isConfigured ? 'text-slate-500' : (selectedLayoutViTriStats.remaining > 0 ? 'text-emerald-700' : 'text-red-700')">Sức chứa còn lại</span>
                   <span class="font-bold text-sm" :class="!selectedLayoutViTriStats.isConfigured ? 'text-slate-500' : (selectedLayoutViTriStats.remaining > 0 ? 'text-emerald-800' : 'text-red-700')">{{ selectedLayoutViTriStats.isConfigured ? selectedLayoutViTriStats.remaining + ' PL' : '-' }}</span>
                 </div>
               </div>
             </div>
             
             <div>
               <button @click="confirmNhapKhoLayoutSelection" class="px-8 py-3 bg-blue-600 text-white rounded-xl hover:bg-blue-700 font-bold shadow-lg transition-transform hover:scale-105 flex items-center gap-2 text-lg">
                 <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"></path></svg>
                 Chọn vị trí này
               </button>
             </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal Danh sách Vị trí kho -->
    <div v-if="showLocationListModal" class="fixed inset-0 z-[70] flex items-center justify-center bg-black bg-opacity-70 p-3 sm:p-6">
      <div class="bg-white rounded-xl w-full max-w-6xl h-[90vh] shadow-2xl flex flex-col overflow-hidden">
        <div class="px-6 py-4 border-b border-slate-200 flex flex-wrap justify-between items-center gap-3 bg-slate-50">
          <div class="flex flex-wrap items-center gap-3">
            <h3 class="text-xl font-bold text-slate-800">Danh sách vị trí kho</h3>
            <div v-if="activeLayoutModalProduct" class="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-emerald-100 border border-emerald-300 text-emerald-900 text-xs font-semibold">
              <span>SP: <b>{{ activeLayoutModalProduct.maSanPham }}</b> - {{ activeLayoutModalProduct.tenSanPham }}</span>
              <span class="px-1.5 py-0.5 rounded bg-emerald-600 text-white font-bold">
                Block Stacking: {{ activeLayoutModalProduct.blockStacking || 1 }} tầng
              </span>
            </div>
          </div>
          <button @click="showLocationListModal = false" class="text-slate-400 hover:text-slate-600 bg-slate-200 hover:bg-slate-300 rounded-full p-1.5 transition-colors">
            <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>

        <!-- Filter & Sort Bar -->
        <div class="px-6 py-3 bg-white border-b border-slate-200 flex flex-wrap items-center justify-between gap-3">
          <div class="flex flex-wrap items-center gap-3">
            <input
              v-model="locationListSearch"
              type="text"
              placeholder="Tìm vị trí hoặc mã/tên sản phẩm..."
              class="px-3 py-1.5 border border-slate-300 rounded-lg text-sm w-64 focus:ring-2 focus:ring-blue-500 focus:outline-none"
            >
            <label v-if="activeLayoutModalProduct" class="inline-flex items-center gap-2 text-sm text-emerald-800 font-medium cursor-pointer select-none bg-emerald-50 px-3 py-1.5 rounded-lg border border-emerald-200">
              <input type="checkbox" v-model="locationListOnlySameProduct" class="rounded text-emerald-600 focus:ring-emerald-500">
              Chỉ hiện vị trí cùng sản phẩm
            </label>
          </div>
          <div class="flex items-center gap-2 text-xs">
            <span class="text-slate-500 font-semibold">Sắp xếp:</span>
            <button
              type="button"
              @click="locationListSortMode = 'smart'"
              :class="['px-3 py-1.5 rounded-lg font-semibold transition-colors', locationListSortMode === 'smart' ? 'bg-blue-600 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200']"
            >
              Cùng SP → DOD → Vị trí
            </button>
            <button
              type="button"
              @click="locationListSortMode = 'vitri'"
              :class="['px-3 py-1.5 rounded-lg font-semibold transition-colors', locationListSortMode === 'vitri' ? 'bg-blue-600 text-white' : 'bg-slate-100 text-slate-600 hover:bg-slate-200']"
            >
              Chỉ theo Vị trí
            </button>
          </div>
        </div>

        <!-- Table -->
        <div class="flex-1 overflow-auto relative">
          <div v-if="loadingLayout" class="absolute inset-0 flex items-center justify-center bg-white/60 z-20">
            <div class="animate-spin rounded-full h-10 w-10 border-b-2 border-blue-600"></div>
          </div>

          <table class="w-full text-sm border-collapse">
            <thead class="bg-slate-100 text-xs text-slate-600 uppercase sticky top-0 z-10 shadow-sm">
              <tr>
                <th class="px-4 py-3 text-left font-bold border-b border-r border-slate-200 w-32">Vị trí</th>
                <th class="px-3 py-3 text-center font-bold border-b border-r border-slate-200 w-24">Sức chứa</th>
                <th class="px-3 py-3 text-center font-bold border-b border-r border-slate-200 w-28">Sử dụng hiện tại</th>
                <th class="px-3 py-3 text-center font-bold border-b border-r border-slate-200 w-28">Sức chứa còn lại</th>
                <th class="px-4 py-3 text-left font-bold border-b border-r border-slate-200">Chi tiết các sản phẩm đang chứa (sắp xếp theo DOD)</th>
                <th class="px-3 py-3 text-center font-bold border-b border-slate-200 w-24">Chọn</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-200">
              <tr
                v-for="row in filteredLocationListRows"
                :key="row.item.id"
                @click="applySelectedLocation(row.item.maLocal)"
                :class="[
                  'cursor-pointer transition-colors',
                  row.stats.hasSameProduct ? 'bg-emerald-50 hover:bg-emerald-100/90' : 'bg-white hover:bg-blue-50/60'
                ]"
              >
                <td class="px-4 py-3 border-r border-slate-200 align-top" :class="row.stats.hasSameProduct ? 'bg-emerald-100/80' : ''">
                  <div class="font-black text-base" :class="row.stats.hasSameProduct ? 'text-emerald-900' : 'text-slate-800'">{{ row.item.maLocal }}</div>
                  <div v-if="row.item.hang || row.item.cot" class="text-[11px] text-slate-500">Dãy: {{ row.item.hang || '-' }} • STT: {{ row.item.cot || '-' }}</div>
                  <div v-if="row.item.palletWidth > 0 && row.item.palletLength > 0" class="text-[11px] font-semibold text-indigo-700 mt-0.5">
                    R{{ row.item.palletWidth }} × D{{ row.item.palletLength }} ({{ row.stats.blockStacking }} tầng)
                  </div>
                </td>
                <td class="px-3 py-3 text-center border-r border-slate-200 align-top font-bold text-slate-700">
                  {{ row.stats.isConfigured ? row.stats.capacity + ' PL' : '-' }}
                </td>
                <td class="px-3 py-3 text-center border-r border-slate-200 align-top font-bold text-amber-700">
                  {{ row.stats.used }} PL
                </td>
                <td class="px-3 py-3 text-center border-r border-slate-200 align-top font-black">
                  <span
                    v-if="row.stats.isConfigured"
                    class="inline-block px-2 py-0.5 rounded-full text-xs"
                    :class="row.stats.remaining > 0 ? 'bg-emerald-100 text-emerald-800 border border-emerald-300' : 'bg-red-100 text-red-700 border border-red-300'"
                  >
                    {{ row.stats.remaining > 0 ? row.stats.remaining + ' PL' : 'Đầy (0)' }}
                  </span>
                  <span v-else class="text-slate-400 text-xs font-normal">Chưa cài đặt</span>
                </td>
                <td class="px-4 py-2.5 border-r border-slate-200 align-top">
                  <div v-if="row.sortedStockItems.length === 0" class="text-xs text-slate-400 italic">Trống</div>
                  <div v-else class="space-y-1.5">
                    <div
                      v-for="(st, sIdx) in row.sortedStockItems"
                      :key="sIdx"
                      class="flex flex-wrap items-center justify-between gap-2 px-2.5 py-1.5 rounded-lg border text-xs"
                      :class="st.isSameProduct ? 'bg-emerald-100 border-emerald-400 text-emerald-950 font-semibold' : 'bg-slate-50 border-slate-200 text-slate-700'"
                    >
                      <div class="flex items-center gap-2 min-w-0">
                        <span v-if="st.isHold" class="px-1.5 py-0.5 rounded text-[10px] font-black bg-red-600 text-white shrink-0">HOLD</span>
                        <span class="font-bold shrink-0" :class="st.isSameProduct ? 'text-emerald-900' : 'text-blue-700'">{{ st.maHang }}</span>
                        <span class="truncate">{{ st.tenSanPham }}</span>
                      </div>
                      <div class="flex items-center gap-2 shrink-0">
                        <span class="font-bold text-slate-800">{{ st.chan }} chẵn<span v-if="st.le > 0"> / {{ st.le }} lẻ</span></span>
                        <span v-if="st.hanSuDung" class="text-[11px] text-slate-500">HSD: {{ formatDate(st.hanSuDung) }}</span>
                        <span
                          v-if="st.dodLabel"
                          class="px-2 py-0.5 rounded text-[10px] font-bold whitespace-nowrap"
                          :style="{ backgroundColor: st.dodBgColor || '#E2E8F0', color: st.dodTextColor || '#1E293B' }"
                        >
                          {{ st.dodLabel }}
                        </span>
                      </div>
                    </div>
                  </div>
                </td>
                <td class="px-3 py-3 text-center align-top">
                  <button
                    type="button"
                    @click.stop="applySelectedLocation(row.item.maLocal)"
                    class="px-3 py-1.5 bg-blue-600 hover:bg-blue-700 text-white rounded-lg text-xs font-bold shadow-sm transition-colors"
                  >
                    Chọn
                  </button>
                </td>
              </tr>
              <tr v-if="filteredLocationListRows.length === 0">
                <td colspan="6" class="px-6 py-10 text-center text-slate-400">Không tìm thấy vị trí phù hợp</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    
    <!-- Modal Hold / UnHold -->
    <div v-if="showHoldUnHoldModal && selectedHoldItem" class="fixed inset-0 z-[75] flex items-center justify-center bg-black/60 backdrop-blur-sm p-4">
      <div class="bg-white rounded-2xl w-full max-w-2xl shadow-2xl overflow-hidden border border-slate-200">
        <!-- Modal Header -->
        <div
          class="px-6 py-4 border-b flex items-center justify-between"
          :class="selectedHoldItem.isHold ? 'bg-emerald-50 border-emerald-200' : 'bg-amber-50 border-amber-200'"
        >
          <div class="flex items-center gap-3">
            <div
              class="w-10 h-10 rounded-xl flex items-center justify-center"
              :class="selectedHoldItem.isHold ? 'bg-emerald-600 text-white' : 'bg-amber-500 text-white'"
            >
              <svg v-if="selectedHoldItem.isHold" class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 11V7a4 4 0 118 0m-4 8v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2z" />
              </svg>
              <svg v-else class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
              </svg>
            </div>
            <div>
              <h3 class="text-lg font-bold text-slate-900">
                {{ selectedHoldItem.isHold ? 'UnHold sản phẩm' : 'Hold sản phẩm' }}
              </h3>
              <p class="text-xs text-slate-600">
                Vị trí: <b class="text-slate-900">{{ selectedHoldItem.viTri }}</b> •
                Trạng thái hiện tại:
                <span v-if="selectedHoldItem.isHold" class="font-bold text-red-600">Đang Hold</span>
                <span v-else class="font-bold text-emerald-700">Bình thường</span>
              </p>
            </div>
          </div>
          <button
            type="button"
            @click="closeHoldUnHoldModal"
            class="text-slate-400 hover:text-slate-600 bg-white/80 hover:bg-white rounded-full p-1.5 transition-colors"
          >
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>

        <!-- Modal Body -->
        <div class="p-6 space-y-5">
          <!-- Product Info -->
          <div class="bg-slate-50 rounded-xl p-4 border border-slate-200 grid grid-cols-2 sm:grid-cols-3 gap-3 text-xs">
            <div>
              <span class="text-slate-500 block">Mã sản phẩm</span>
              <span class="font-bold text-blue-700 text-sm">{{ selectedHoldItem.maHang }}</span>
            </div>
            <div class="col-span-2">
              <span class="text-slate-500 block">Tên sản phẩm</span>
              <span class="font-semibold text-slate-800 text-sm">{{ selectedHoldItem.tenSanPham }}</span>
            </div>
            <div>
              <span class="text-slate-500 block">NSX / HSD</span>
              <span class="font-semibold text-slate-700">
                {{ selectedHoldItem.ngaySanXuat ? formatDate(selectedHoldItem.ngaySanXuat) : '-' }} /
                {{ selectedHoldItem.hanSuDung ? formatDate(selectedHoldItem.hanSuDung) : '-' }}
              </span>
            </div>
            <div>
              <span class="text-slate-500 block">Định lượng (CS/PL)</span>
              <span class="font-bold text-slate-800">{{ holdModalDinhLuong || 0 }}</span>
            </div>
            <div>
              <span class="text-slate-500 block">Trạng thái DOD</span>
              <span
                v-if="selectedHoldItem.dodLabel"
                class="inline-block mt-0.5 px-2 py-0.5 rounded text-[11px] font-bold"
                :style="{ backgroundColor: selectedHoldItem.dodBgColor || '#E2E8F0', color: selectedHoldItem.dodTextColor || '#1E293B' }"
              >
                {{ selectedHoldItem.dodLabel }}
              </span>
              <span v-else class="text-slate-500">-</span>
            </div>
          </div>

          <!-- Quantity Input & Chẵn/Lẻ Conversion Table -->
          <div class="border border-slate-200 rounded-xl overflow-hidden">
            <table class="w-full text-sm border-collapse">
              <thead class="bg-slate-100 text-xs text-slate-600 uppercase">
                <tr>
                  <th class="px-4 py-2.5 text-center font-bold border-b border-r border-slate-200">
                    {{ selectedHoldItem.isHold ? 'SL đang Hold' : 'Tồn hiện tại' }}
                  </th>
                  <th class="px-4 py-2.5 text-center font-bold border-b border-r border-slate-200 w-44">
                    {{ selectedHoldItem.isHold ? 'SL UnHold' : 'SL Hold' }}
                  </th>
                  <th class="px-4 py-2.5 text-center font-bold border-b border-r border-slate-200">Số chẵn</th>
                  <th class="px-4 py-2.5 text-center font-bold border-b border-slate-200">Số lẻ</th>
                </tr>
              </thead>
              <tbody class="bg-white">
                <tr>
                  <td class="px-4 py-3 text-center border-r border-slate-200">
                    <div class="font-black text-base text-slate-800">{{ (selectedHoldItem.tong || 0).toLocaleString('vi-VN') }}</div>
                    <div class="text-[11px] text-slate-500">{{ selectedHoldItem.chan || 0 }} chẵn / {{ selectedHoldItem.le || 0 }} lẻ</div>
                  </td>
                  <td class="px-4 py-3 text-center border-r border-slate-200">
                    <div class="flex items-center gap-1.5">
                      <input
                        type="number"
                        v-model.number="holdModalSoLuong"
                        min="1"
                        :max="selectedHoldItem.tong || 0"
                        class="w-full text-center border border-slate-300 rounded-lg py-1.5 px-2 font-bold text-slate-900 focus:ring-2 focus:ring-amber-500 focus:border-amber-500 focus:outline-none"
                        placeholder="Nhập SL..."
                      />
                      <button
                        type="button"
                        @click="holdModalSoLuong = selectedHoldItem.tong || 0"
                        class="px-2 py-1.5 text-[11px] font-bold bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-lg shrink-0"
                        title="Chọn toàn bộ số lượng"
                      >
                        Hết
                      </button>
                    </div>
                  </td>
                  <td class="px-4 py-3 text-center border-r border-slate-200">
                    <span class="inline-flex items-center px-2.5 py-1 rounded-lg bg-blue-50 text-blue-700 font-black text-base">
                      {{ holdModalSplit.chan }}
                    </span>
                  </td>
                  <td class="px-4 py-3 text-center">
                    <span class="inline-flex items-center px-2.5 py-1 rounded-lg bg-indigo-50 text-indigo-700 font-black text-base">
                      {{ holdModalSplit.le }}
                    </span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <!-- Optional Note -->
          <div v-if="!selectedHoldItem.isHold">
            <label class="block text-xs font-semibold text-slate-600 mb-1">Ghi chú / Lý do Hold (không bắt buộc)</label>
            <input
              v-model="holdModalNote"
              type="text"
              placeholder="Ví dụ: Chờ kiểm tra chất lượng, giữ cho đơn đặc biệt..."
              class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm focus:ring-2 focus:ring-amber-500 focus:border-amber-500 focus:outline-none"
            />
          </div>
          <div v-else-if="selectedHoldItem.holdNote || selectedHoldItem.holdBy" class="bg-amber-50 border border-amber-200 rounded-lg px-3 py-2 text-xs text-amber-900">
            <span v-if="selectedHoldItem.holdNote"><b>Lý do Hold:</b> {{ selectedHoldItem.holdNote }}</span>
            <span v-if="selectedHoldItem.holdBy" class="ml-3"><b>Người Hold:</b> {{ selectedHoldItem.holdBy }}</span>
          </div>
        </div>

        <!-- Modal Footer -->
        <div class="px-6 py-4 bg-slate-50 border-t border-slate-200 flex items-center justify-end gap-3">
          <button
            type="button"
            @click="closeHoldUnHoldModal"
            :disabled="holdModalSubmitting"
            class="px-5 py-2 bg-white border border-slate-300 text-slate-700 hover:bg-slate-100 rounded-lg font-semibold text-sm transition-colors"
          >
            Đóng
          </button>
          <button
            v-if="selectedHoldItem.isHold"
            type="button"
            @click="submitUnHoldAction"
            :disabled="holdModalSubmitting || !holdModalSoLuong || holdModalSoLuong <= 0 || holdModalSoLuong > (selectedHoldItem.tong || 0)"
            class="px-6 py-2 bg-emerald-600 hover:bg-emerald-700 text-white rounded-lg font-bold text-sm shadow-sm transition-colors disabled:opacity-50 flex items-center gap-2"
          >
            <span>{{ holdModalSubmitting ? 'Đang xử lý...' : 'UnHold' }}</span>
          </button>
          <button
            v-else
            type="button"
            @click="submitHoldAction"
            :disabled="holdModalSubmitting || !holdModalSoLuong || holdModalSoLuong <= 0 || holdModalSoLuong > (selectedHoldItem.tong || 0)"
            class="px-6 py-2 bg-amber-600 hover:bg-amber-700 text-white rounded-lg font-bold text-sm shadow-sm transition-colors disabled:opacity-50 flex items-center gap-2"
          >
            <span>{{ holdModalSubmitting ? 'Đang xử lý...' : 'Hold' }}</span>
          </button>
        </div>
      </div>
    </div>

    <GuardAuditModal 
      :show="showAuditModal" 
      :xe="selectedAuditXe" 
      @close="closeAuditModal"
      @success="handleAuditSuccess"
    />

    <!-- Modal: Từ chối chuyến xe -->
    <div v-if="showRejectModal" class="fixed inset-0 bg-slate-900/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl w-full max-w-md overflow-hidden shadow-2xl flex flex-col">
        <div class="p-4 border-b border-slate-100 flex justify-between items-center bg-red-50">
          <h3 class="font-bold text-red-800 text-lg">Từ chối chuyến xe</h3>
          <button @click="showRejectModal = false" class="text-red-400 hover:text-red-600 p-2 rounded-full hover:bg-red-100 transition-colors">
            <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 6 6 18"/><path d="m6 6 12 12"/></svg>
          </button>
        </div>
        <div class="p-5">
          <p class="text-sm text-slate-600 mb-3">Vui lòng nhập lý do từ chối chuyến xe này. Phiếu đăng ký sẽ bị hủy và lái xe sẽ phải đăng ký lại nếu muốn tiếp tục.</p>
          <textarea v-model="rejectReason" rows="3" class="w-full border border-slate-300 rounded-lg p-3 text-sm focus:outline-none focus:ring-2 focus:ring-red-500 focus:border-red-500" placeholder="Ví dụ: Xe không đảm bảo an toàn, sai thông tin..."></textarea>
        </div>
        <div class="p-4 border-t border-slate-100 bg-slate-50 flex justify-end gap-2">
          <button @click="showRejectModal = false" :disabled="isRejecting" class="px-5 py-2.5 bg-white border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 font-medium transition-colors shadow-sm disabled:opacity-50">
            Hủy bỏ
          </button>
          <button @click="submitRejectDangKy" :disabled="isRejecting" class="px-5 py-2.5 bg-red-600 text-white font-bold rounded-lg hover:bg-red-700 transition-colors shadow-sm disabled:opacity-50">
            {{ isRejecting ? 'Đang xử lý...' : 'Xác nhận Từ chối' }}
          </button>
        </div>
      </div>
    </div>
    
    <!-- Modal 3: View Load Ticket (Phiếu cẩu hàng xuất / nhập / vỏ / trả về) -->
    <div v-if="showViewLoadTicketModal" class="fixed inset-0 bg-slate-900/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl shadow-xl w-full max-w-4xl max-h-[90vh] flex flex-col overflow-hidden">
        <!-- Content to Print -->
        <div id="print-load-ticket" class="overflow-y-auto flex-1 flex flex-col">
          <!-- Header -->
          <div class="p-6 border-b border-slate-100 flex justify-between items-center bg-slate-50">
            <div>
              <h2 class="text-2xl font-bold text-slate-800">{{ viewLoadTicketMeta.title }}</h2>
              <p class="text-slate-500 mt-1">Biển số xe: <span class="font-bold text-blue-600">{{ viewLoadTicketData.xe?.bienSo || 'N/A' }}</span> - Tài xế: {{ viewLoadTicketData.xe?.tenLaiXe || 'N/A' }}</p>
              <p v-if="viewLoadTicketDocsText" class="text-slate-500 mt-0.5 text-sm">
                {{ viewLoadTicketMeta.docLabel }}: <span class="font-semibold text-slate-700">{{ viewLoadTicketDocsText }}</span>
              </p>
              <p v-if="viewLoadTicketTraVeInfo" class="text-slate-500 mt-0.5 text-sm">
                {{ viewLoadTicketTraVeInfo }}
              </p>
              <p class="text-slate-500 mt-0.5 text-sm">
                Thủ kho: <span class="font-semibold text-slate-700">{{ viewLoadTicketData.items?.[0]?.tenNhanVien || 'N/A' }}</span>
                | Thời gian: <span class="font-semibold text-slate-700">{{ viewLoadTicketData.items?.[0]?.thoiGian ? formatDate(viewLoadTicketData.items[0].thoiGian, true) : 'N/A' }}</span>
              </p>
            </div>
            <button @click="showViewLoadTicketModal = false" class="text-slate-400 hover:text-slate-600 p-2 rounded-full hover:bg-slate-100 transition-colors print:hidden">
              <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
            </button>
          </div>

          <!-- Body -->
          <div class="p-6 bg-slate-50/50 space-y-6">
          <div class="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden">
            <h3 class="font-bold text-slate-800 p-4 border-b border-slate-100 bg-slate-50">{{ viewLoadTicketMeta.detailHeading }}</h3>
            <div class="overflow-x-auto">
              <table class="w-full text-left border-collapse min-w-max">
                <thead>
                  <tr class="bg-slate-50/50 text-slate-500 text-xs uppercase tracking-wider">
                    <th class="px-4 py-3 font-semibold border-b border-slate-100">Mã hàng</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100">Tên hàng</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-center">Vị trí</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-right">Số lượng</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-center">ĐVT</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-right">Chẵn (Pallet)</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-right">Lẻ</th>
                  </tr>
                </thead>
                <tbody class="text-sm divide-y divide-slate-50">
                  <tr v-if="!computedViewLoadTicketItemsGrouped || computedViewLoadTicketItemsGrouped.length === 0">
                    <td colspan="7" class="px-4 py-6 text-center text-slate-500">{{ viewLoadTicketMeta.emptyText }}</td>
                  </tr>
                  <tr v-for="item in computedViewLoadTicketItemsGrouped" :key="item.id" class="hover:bg-slate-50/80 transition-colors">
                    <td class="px-4 py-3 font-medium text-slate-800">{{ item.maSanPham }}</td>
                    <td class="px-4 py-3 text-slate-600">{{ item.tenSanPham }}</td>
                    <td class="px-4 py-3 text-center">
                      <span class="px-2 py-1 bg-amber-100 text-amber-800 rounded-md font-bold text-xs">{{ item.viTri }}</span>
                    </td>
                    <td class="px-4 py-3 text-right font-bold text-slate-900">{{ item.soLuong || 0 }}</td>
                    <td class="px-4 py-3 text-center text-xs font-medium text-slate-600">{{ item.donViTinh }}</td>
                    <td class="px-4 py-3 text-right font-semibold text-blue-600">{{ item.soLuongChan || 0 }}</td>
                    <td class="px-4 py-3 text-right font-semibold text-green-600">{{ item.soLuongLe || 0 }}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Summary -->
          <div v-if="viewLoadTicketData.items && viewLoadTicketData.items.length > 0" class="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden">
            <h3 class="font-bold text-slate-800 p-4 border-b border-slate-100 bg-slate-50">Tổng hợp theo mặt hàng</h3>
            <div class="overflow-x-auto">
              <table class="w-full text-left border-collapse min-w-max">
                <thead>
                  <tr class="bg-slate-50/50 text-slate-500 text-xs uppercase tracking-wider">
                    <th class="px-4 py-3 font-semibold border-b border-slate-100">Mã hàng</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100">Tên hàng</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-right">Tổng số lượng</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-center">ĐVT</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-right">Tổng chẵn (Pallet)</th>
                    <th class="px-4 py-3 font-semibold border-b border-slate-100 text-right">Tổng lẻ</th>
                  </tr>
                </thead>
                <tbody class="text-sm divide-y divide-slate-50">
                  <tr v-for="(summary, ma) in computedViewLoadTicketSummary" :key="ma" class="hover:bg-slate-50/80 transition-colors">
                    <td class="px-4 py-3 font-medium text-slate-800">{{ ma }}</td>
                    <td class="px-4 py-3 text-slate-600">{{ summary.tenSanPham }}</td>
                    <td class="px-4 py-3 text-right font-bold text-slate-900">{{ summary.tongSoLuong }}</td>
                    <td class="px-4 py-3 text-center text-xs font-medium text-slate-600">{{ summary.donViTinh }}</td>
                    <td class="px-4 py-3 text-right font-bold text-blue-600">{{ summary.tongChan }}</td>
                    <td class="px-4 py-3 text-right font-bold text-green-600">{{ summary.tongLe }}</td>
                  </tr>
                  <!-- Grand Total -->
                  <tr class="bg-slate-100">
                    <td colspan="2" class="px-4 py-3 font-bold text-slate-800 text-right">TỔNG CỘNG:</td>
                    <td class="px-4 py-3 text-right font-black text-slate-900 text-base">
                      {{ Object.values(computedViewLoadTicketSummary).reduce((sum, item) => sum + item.tongSoLuong, 0) }}
                    </td>
                    <td class="px-4 py-3"></td>
                    <td class="px-4 py-3 text-right font-black text-blue-700 text-base">
                      {{ Object.values(computedViewLoadTicketSummary).reduce((sum, item) => sum + item.tongChan, 0) }}
                    </td>
                    <td class="px-4 py-3 text-right font-black text-green-700 text-base">
                      {{ Object.values(computedViewLoadTicketSummary).reduce((sum, item) => sum + item.tongLe, 0) }}
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
        </div>

        <!-- Footer -->
        <div class="p-4 border-t border-slate-100 bg-slate-50 flex justify-end gap-3">
          <button @click="printTicket" class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 font-medium transition-colors shadow-sm flex items-center gap-2">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z"></path></svg>
            In Phiếu
          </button>
          <button @click="showViewLoadTicketModal = false" class="px-6 py-2 bg-white border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 font-medium transition-colors shadow-sm">
            Đóng
          </button>
        </div>
      </div>
    </div>
    <!-- Modal Đếm kho (Bảng đếm) -->
    <div v-if="showDemKhoModal" class="fixed inset-0 bg-black/60 z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl w-[95%] max-w-7xl max-h-[90vh] flex flex-col shadow-2xl overflow-hidden">
        <div class="flex justify-between items-center p-6 border-b border-slate-200 bg-slate-50">
          <div>
            <h3 class="text-2xl font-bold text-slate-800">Bảng đếm kho</h3>
            <p class="text-blue-600 font-medium text-lg mt-1">Vị trí: {{ demKhoData?.viTri }}</p>
          </div>
          <div class="flex items-center gap-4">
            <button @click="showAddProductModal = true" class="px-4 py-2 bg-indigo-50 text-indigo-700 hover:bg-indigo-100 font-semibold rounded-lg text-sm border border-indigo-200 transition-colors flex items-center gap-2">
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4"></path></svg>
              Thêm sản phẩm
            </button>
            <button @click="showDemKhoModal = false" class="text-slate-400 hover:text-slate-600 transition-colors p-2 bg-slate-200 rounded-full hover:bg-slate-300">
              <svg class="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
            </button>
          </div>
        </div>
        
        <div class="flex-1 overflow-auto p-6 bg-slate-50/50">
          <table class="w-full text-sm border-collapse bg-white shadow-sm rounded-lg overflow-hidden border border-slate-200">
            <thead>
              <tr class="bg-slate-100 border-b border-slate-200">
                <th rowspan="2" class="px-3 py-2 text-left font-bold text-slate-700 border-r border-slate-200 bg-slate-100">Mã hàng</th>
                <th colspan="2" class="px-3 py-2 text-center font-bold text-blue-700 border-r border-slate-200 bg-blue-50">SỐ HIỆN TẠI</th>
                <th colspan="2" class="px-3 py-2 text-center font-bold text-amber-700 border-r border-slate-200 bg-amber-50">SỐ ĐẾM</th>
                <th colspan="2" class="px-3 py-2 text-center font-bold text-emerald-700 border-r border-slate-200 bg-emerald-50">CHÊNH LỆCH</th>
                <th rowspan="2" class="px-3 py-2 text-left font-bold text-slate-700 border-r border-slate-200 bg-slate-100">Tên sản phẩm</th>
                <th rowspan="2" class="px-3 py-2 text-center font-bold text-slate-700 border-r border-slate-200 bg-slate-100">Ngày SX</th>
                <th rowspan="2" class="px-3 py-2 text-center font-bold text-slate-700 border-r border-slate-200 bg-slate-100">Hạn SD</th>
                <th rowspan="2" class="px-3 py-2 text-left font-bold text-slate-700 bg-slate-100 w-48">Ghi chú</th>
              </tr>
              <tr class="bg-slate-50 border-b border-slate-200">
                <!-- SỐ HIỆN TẠI -->
                <th class="px-3 py-2 text-center font-semibold text-slate-600 border-r border-slate-200">Chẵn</th>
                <th class="px-3 py-2 text-center font-semibold text-slate-600 border-r border-slate-200">Lẻ</th>
                <!-- SỐ ĐẾM -->
                <th class="px-3 py-2 text-center font-semibold text-slate-600 border-r border-slate-200">Chẵn</th>
                <th class="px-3 py-2 text-center font-semibold text-slate-600 border-r border-slate-200">Lẻ</th>
                <!-- CHÊNH LỆCH -->
                <th class="px-3 py-2 text-center font-semibold text-slate-600 border-r border-slate-200">Chẵn</th>
                <th class="px-3 py-2 text-center font-semibold text-slate-600 border-r border-slate-200">Lẻ</th>
              </tr>
            </thead>
            <tbody>
              <tr v-if="!demKhoData?.chiTiets || demKhoData.chiTiets.length === 0">
                <td colspan="11" class="px-4 py-8 text-center text-slate-500 font-medium">Chưa có sản phẩm nào ghi nhận tại vị trí này.</td>
              </tr>
              <tr v-for="(ct, index) in demKhoData?.chiTiets" :key="index" class="border-b border-slate-100 hover:bg-slate-50 transition-colors">
                <td class="px-3 py-2 font-bold text-slate-800 border-r border-slate-100">{{ ct.maSanPham }}</td>
                <td class="px-3 py-2 text-center font-medium text-blue-700 border-r border-slate-100 bg-blue-50/30">{{ ct.tonChanHienTai }}</td>
                <td class="px-3 py-2 text-center font-medium text-blue-700 border-r border-slate-100 bg-blue-50/30">{{ ct.tonLeHienTai }}</td>
                
                <!-- Input số đếm -->
                <td class="px-2 py-1 text-center border-r border-slate-100 bg-amber-50/30">
                  <input type="number" v-model.number="ct.soDemChan" :disabled="demKhoData?.id > 0" min="0" class="w-full text-center border border-slate-300 rounded px-2 py-1 text-slate-800 focus:ring-2 focus:ring-amber-500 focus:outline-none bg-white font-medium disabled:bg-slate-100 disabled:text-slate-500">
                </td>
                <td class="px-2 py-1 text-center border-r border-slate-100 bg-amber-50/30">
                  <input type="number" v-model.number="ct.soDemLe" :disabled="demKhoData?.id > 0" min="0" class="w-full text-center border border-slate-300 rounded px-2 py-1 text-slate-800 focus:ring-2 focus:ring-amber-500 focus:outline-none bg-white font-medium disabled:bg-slate-100 disabled:text-slate-500">
                </td>
                
                <!-- Chênh lệch = Số đếm - Hiện tại -->
                <td class="px-3 py-2 text-center font-bold border-r border-slate-100" :class="getChenhLechColor(ct.soDemChan - ct.tonChanHienTai)">{{ ct.soDemChan - ct.tonChanHienTai }}</td>
                <td class="px-3 py-2 text-center font-bold border-r border-slate-100" :class="getChenhLechColor(ct.soDemLe - ct.tonLeHienTai)">{{ ct.soDemLe - ct.tonLeHienTai }}</td>
                
                <td class="px-3 py-2 text-slate-700 border-r border-slate-100 max-w-[200px] truncate" :title="ct.tenSanPham">{{ ct.tenSanPham }}</td>
                <td class="px-3 py-2 text-center text-slate-600 border-r border-slate-100">{{ formatDate(ct.ngaySanXuat) }}</td>
                <td class="px-3 py-2 text-center text-slate-600 border-r border-slate-100">{{ formatDate(ct.hanSuDung) }}</td>
                <td class="px-2 py-1 bg-white">
                  <input type="text" v-model="ct.ghiChu" :disabled="demKhoData?.id > 0" class="w-full border border-slate-300 rounded px-2 py-1 text-slate-800 focus:ring-2 focus:ring-blue-500 focus:outline-none text-sm placeholder:text-slate-400 disabled:bg-slate-100 disabled:text-slate-500" placeholder="Nhập ghi chú...">
                </td>
              </tr>
            </tbody>
          </table>
          <div class="mt-4 px-1">
            <label class="block text-sm font-medium text-slate-700 mb-1">Ghi chú chung cho phiếu đếm (Tuỳ chọn)</label>
            <input type="text" v-model="demKhoData.ghiChu" :disabled="demKhoData?.id > 0" class="w-full border border-slate-300 rounded-lg px-4 py-2 text-slate-800 focus:ring-2 focus:ring-blue-500 focus:outline-none disabled:bg-slate-100 disabled:text-slate-500" placeholder="Nhập ghi chú nếu cần...">
          </div>
        </div>
        
        <div class="p-6 border-t border-slate-200 flex justify-end gap-3 bg-white rounded-b-2xl">
          <button @click="showDemKhoModal = false" class="px-6 py-2.5 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 font-medium transition-colors">Đóng</button>
          <button @click="submitDemKho" class="px-8 py-2.5 bg-blue-600 hover:bg-blue-700 text-white rounded-lg font-bold transition-colors shadow-sm flex items-center gap-2">
            Lưu vào bảng đếm
          </button>
        </div>
      </div>
    </div>
    
    <!-- Modal Thêm sản phẩm ngoài danh mục -->
    <div v-if="showAddProductModal" class="fixed inset-0 bg-black/60 z-[60] flex items-center justify-center p-4">
      <div class="bg-white rounded-xl w-[95%] max-w-md shadow-2xl overflow-hidden">
        <div class="p-5 border-b border-slate-200 bg-slate-50 flex justify-between items-center">
          <h3 class="text-lg font-bold text-slate-800">Thêm sản phẩm đếm</h3>
          <button @click="showAddProductModal = false" class="text-slate-400 hover:text-slate-600">
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>
        <div class="p-5 space-y-4">
          <div>
            <label class="block text-sm font-medium text-slate-700 mb-1">Mã sản phẩm *</label>
            <input list="productListDatalist" v-model="addProductForm.maSanPham" class="w-full border border-slate-300 rounded-lg px-3 py-2 focus:ring-2 focus:ring-blue-500 focus:outline-none" placeholder="Nhập mã SP...">
            <datalist id="productListDatalist">
              <option v-for="sp in productsList" :key="sp.maSanPham" :value="sp.maSanPham">{{ sp.tenSanPham }}</option>
            </datalist>
          </div>
          <div>
            <label class="block text-sm font-medium text-slate-700 mb-1">Ngày sản xuất *</label>
            <input type="date" v-model="addProductForm.ngaySanXuat" class="w-full border border-slate-300 rounded-lg px-3 py-2 focus:ring-2 focus:ring-blue-500 focus:outline-none">
          </div>
          <div>
            <label class="block text-sm font-medium text-slate-700 mb-1">
              Hạn sử dụng *
              <span v-if="selectedAddProductForDemKho?.shelfLife > 0" class="text-xs text-blue-600 font-normal ml-1">(Shelf life: {{ selectedAddProductForDemKho.shelfLife }} ngày)</span>
            </label>
            <input type="date" v-model="addProductForm.hanSuDung" class="w-full border border-slate-300 rounded-lg px-3 py-2 focus:ring-2 focus:ring-blue-500 focus:outline-none">
          </div>
          <div>
            <label class="block text-sm font-medium text-slate-700 mb-1">Ghi chú (Tuỳ chọn)</label>
            <input type="text" v-model="addProductForm.ghiChu" class="w-full border border-slate-300 rounded-lg px-3 py-2 focus:ring-2 focus:ring-blue-500 focus:outline-none" placeholder="Nhập ghi chú...">
          </div>
        </div>
        <div class="p-5 border-t border-slate-200 flex justify-end gap-3 bg-slate-50">
          <button @click="showAddProductModal = false" class="px-4 py-2 border border-slate-300 rounded-lg font-medium hover:bg-slate-100">Hủy</button>
          <button @click="handleAddProductToDemKho" class="px-6 py-2 bg-indigo-600 text-white font-bold rounded-lg hover:bg-indigo-700 shadow-sm">Thêm vào</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import * as XLSX from 'xlsx'

definePageMeta({
  layout: false,
  title: 'Dashboard Nhân viên'
})

const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl
const router = useRouter()

const nhanvienInfo = ref(null)
const khohangInfo = ref(null)

const vehicles = ref([])
const loading = ref(true)
const layoutItems = ref([])
const layoutTonKhoData = ref([])
const demKhoProductFilter = ref('')
const hoveredLayoutModalItem = ref(null)
const hoveredDemKhoLayoutItem = ref(null)

const isLayoutLocalItem = (item) => {
  return Boolean(item && ((!item.elementType && !String(item.maLocal || '').startsWith('LINE_')) || item.elementType === 'local'))
}

const onHoverLayoutModalItem = (item) => {
  hoveredLayoutModalItem.value = isLayoutLocalItem(item) ? item : null
}

const onHoverDemKhoLayoutItem = (item) => {
  hoveredDemKhoLayoutItem.value = isLayoutLocalItem(item) ? item : null
}

const getFloatingTooltipStyle = (item) => {
  if (!item) return {}
  const centerX = (Number(item.positionX) || 0) + (Number(item.width) || 0) / 2
  const posY = Number(item.positionY) || 0
  const height = Number(item.height) || 0
  const showBelow = posY < 180
  return {
    left: `${centerX}px`,
    top: showBelow ? `${posY + height + 12}px` : `${posY - 12}px`,
    transform: showBelow ? 'translate(-50%, 0)' : 'translate(-50%, -100%)'
  }
}

const calcPalletCapacity = (palletWidth, palletLength, blockStacking = 1) => {
  const w = Number(palletWidth)
  const l = Number(palletLength)
  if (!Number.isFinite(w) || !Number.isFinite(l) || w <= 0 || l <= 0) return null
  const h = Number(blockStacking) > 0 ? Number(blockStacking) : 1
  const fullLayers = Math.floor(h)
  const fracLayer = h - fullLayers
  let total = 0
  for (let k = 0; k < fullLayers; k++) {
    total += w * Math.max(0, l - k)
  }
  if (fracLayer > 0) {
    total += fracLayer * w * Math.max(0, l - fullLayers)
  }
  return Math.round(total * 10) / 10
}

const productsByCodeMap = computed(() => {
  const map = new Map()
  for (const p of productsList.value || []) {
    if (p.maSanPham) {
      map.set(String(p.maSanPham).trim().toUpperCase(), p)
    }
  }
  return map
})

const layoutStockByViTri = computed(() => {
  const map = new Map()
  for (const tk of layoutTonKhoData.value || []) {
    const key = (tk.viTri || '').trim().toUpperCase()
    if (!key) continue
    if (!map.has(key)) {
      map.set(key, { usedPallets: 0, items: [], productCodes: new Set() })
    }
    const entry = map.get(key)
    const chan = Number(tk.soLuongPalletChan) || 0
    const le = Number(tk.soThungLe) || 0
    entry.usedPallets += chan + (le > 0 ? 1 : 0)
    const maHang = (tk.maHang || '').trim().toUpperCase()
    if (maHang) entry.productCodes.add(maHang)
    entry.items.push({
      id: tk.id,
      viTri: tk.viTri || '',
      maHang: tk.maHang || '',
      tenSanPham: tk.tenSanPham || '',
      chan,
      le,
      dinhLuong: Number(tk.dinhLuong) || 0,
      tong: Number(tk.tong) || ((chan * (Number(tk.dinhLuong) || 0)) + le),
      ngaySanXuat: tk.ngaySanXuat || null,
      hanSuDung: tk.hanSuDung || null,
      loaiHang: tk.loaiHang || 'Thành phẩm',
      isHold: Boolean(tk.isHold),
      holdAt: tk.holdAt || null,
      holdBy: tk.holdBy || null,
      holdNote: tk.holdNote || null,
      ghiChu: tk.ghiChu || null,
      dodLevel: tk.dodLevel || null,
      dodBgColor: tk.dodBgColor || null,
      dodTextColor: tk.dodTextColor || null,
      dodLabel: tk.dodNhan || tk.trangThaiDOD || tk.dodLevel || ''
    })
  }
  return map
})

const getDodSortRank = (dodLevel) => {
  switch (String(dodLevel || '').toUpperCase()) {
    case 'WRITE_OFF': return 1
    case 'DISPOSAL': return 2
    case 'CLEARANCE': return 3
    case 'FOCUS': return 4
    case 'NORMAL': return 5
    default: return 6
  }
}

const compareByDodAndHsd = (a, b) => {
  const rankDiff = getDodSortRank(a.dodLevel) - getDodSortRank(b.dodLevel)
  if (rankDiff !== 0) return rankDiff
  const tA = a.hanSuDung ? new Date(a.hanSuDung).getTime() : Number.MAX_SAFE_INTEGER
  const tB = b.hanSuDung ? new Date(b.hanSuDung).getTime() : Number.MAX_SAFE_INTEGER
  return tA - tB
}

const activeLayoutModalProduct = computed(() => {
  if (layoutModalTarget.value === 'nhapkho') {
    return selectedProductForNhapKho.value || null
  }
  if (layoutModalTarget.value === 'dcnb_den' && dcnbDraftItems.value.length > 0) {
    const firstCode = (dcnbDraftItems.value[0]?.maHang || '').trim().toUpperCase()
    return firstCode ? (productsByCodeMap.value.get(firstCode) || { maSanPham: dcnbDraftItems.value[0].maHang, tenSanPham: dcnbDraftItems.value[0].tenSanPham, blockStacking: 1 }) : null
  }
  return null
})

const activeDemKhoFilterProduct = computed(() => {
  const code = demKhoProductFilter.value.trim().toUpperCase()
  if (!code) return null
  return productsByCodeMap.value.get(code) || { maSanPham: code, blockStacking: 1 }
})

const getLayoutLocationStats = (item, targetProduct = null) => {
  const key = (item?.maLocal || '').trim().toUpperCase()
  const stock = layoutStockByViTri.value.get(key)
  const used = stock ? stock.usedPallets : 0
  const targetCode = targetProduct?.maSanPham ? String(targetProduct.maSanPham).trim().toUpperCase() : ''
  const hasSameProduct = Boolean(targetCode && stock?.productCodes?.has(targetCode))

  let blockStacking = 1
  if (targetProduct && Number(targetProduct.blockStacking) > 0) {
    blockStacking = Number(targetProduct.blockStacking)
  } else if (stock && stock.items.length > 0) {
    for (const st of stock.items) {
      const prod = productsByCodeMap.value.get(String(st.maHang || '').trim().toUpperCase())
      if (prod && Number(prod.blockStacking) > 0) {
        blockStacking = Number(prod.blockStacking)
        break
      }
    }
  }

  const capacity = calcPalletCapacity(item?.palletWidth, item?.palletLength, blockStacking)
  const isConfigured = capacity !== null
  const remaining = isConfigured ? Math.max(0, Math.round((capacity - used) * 10) / 10) : null

  return {
    capacity,
    used,
    remaining,
    hasSameProduct,
    blockStacking,
    stockItems: stock ? stock.items : [],
    isConfigured
  }
}

const selectedLayoutViTriStats = computed(() => {
  if (!selectedLayoutViTri.value) return null
  const item = layoutItems.value.find(i => i.maLocal === selectedLayoutViTri.value)
  if (!item) return null
  return getLayoutLocationStats(item, activeLayoutModalProduct.value)
})

const fetchLayoutTonKho = async () => {
  if (!khohangInfo.value?.id) return
  try {
    if (productsList.value.length === 0) {
      await fetchProducts()
    }
    const res = await $fetch(`${apiBase}/TonKhoHienTais/ByKhohang/${khohangInfo.value.id}`)
    layoutTonKhoData.value = res || []
  } catch (err) {
    console.error('Lỗi khi tải tồn kho cho sơ đồ layout:', err)
  }
}

// Layout panning state
const layoutContainer = ref(null)
const isDraggingLayout = ref(false)
const startDragX = ref(0)
const startDragY = ref(0)
const startScrollLeft = ref(0)
const startScrollTop = ref(0)

const onLayoutMouseDown = async (e) => {
  isDraggingLayout.value = true
  startDragX.value = e.clientX
  startDragY.value = e.clientY
  startScrollLeft.value = layoutContainer.value.scrollLeft
  startScrollTop.value = layoutContainer.value.scrollTop
}

const onLayoutMouseMove = async (e) => {
  if (!isDraggingLayout.value || !layoutContainer.value) return
  e.preventDefault()
  const dx = e.clientX - startDragX.value
  const dy = e.clientY - startDragY.value
  layoutContainer.value.scrollLeft = startScrollLeft.value - dx
  layoutContainer.value.scrollTop = startScrollTop.value - dy
}

const onLayoutMouseUp = async () => {
  isDraggingLayout.value = false
}

const onLayoutMouseLeave = async () => {
  isDraggingLayout.value = false
}
const loadingLayout = ref(false)

const getStos = (xe) => {
  if (xe.sTOs && xe.sTOs.length) return xe.sTOs.join(' | ')
  if (xe.stOs && xe.stOs.length) return xe.stOs.join(' | ')
  if (xe.stos && xe.stos.length) return xe.stos.join(' | ')
  return '-'
}

const getShipments = (xe) => {
  if (xe.shipments && xe.shipments.length) return xe.shipments.join(' | ')
  return '-'
}

const extractDocNumber = (ct) => {
  if (!ct) return ''
  return ct.includes(': ') ? ct.split(': ')[1] : ct
}

const groupChungTus = (chungTus) => {
  if (!chungTus || !chungTus.length) return {}
  const groups = {}
  chungTus.forEach(ct => {
    let type = 'Chứng từ khác'
    let doc = ct
    if (ct.includes(': ')) {
      const parts = ct.split(': ')
      type = parts[0]
      doc = parts[1]
    }
    if (!groups[type]) groups[type] = []
    groups[type].push(doc)
  })
  return groups
}

const getDocTypeLabel = (xe, docNumber) => {
  if (!xe || !docNumber) return ''
  if (xe.shipments && xe.shipments.includes(docNumber)) return 'Shipment'
  if (xe.sTOs && xe.sTOs.includes(docNumber)) return 'STO'
  if (xe.stOs && xe.stOs.includes(docNumber)) return 'STO'
  if (xe.stos && xe.stos.includes(docNumber)) return 'STO'
  if (xe.stos && xe.stos.includes(docNumber)) return 'STO'
  return ''
}

const groupDocsByLabel = (xe, docs) => {
  const result = {}
  docs.forEach(doc => {
    const label = getDocTypeLabel(xe, doc) || 'Khác'
    if (!result[label]) result[label] = []
    result[label].push(doc)
  })
  return result
}

const hasChungTuType = (xe, typeName) => {
  if (!xe?.chungTus?.length) return false
  const target = typeName.toLowerCase()
  return xe.chungTus.some(ct => {
    const prefix = ct.includes(': ') ? ct.split(': ')[0].trim().toLowerCase() : ''
    return prefix === target
  })
}

const getChungTusForMenu = (chungTus, ticketType) => {
  const allGroups = groupChungTus(chungTus)
  const filtered = {}
  Object.entries(allGroups).forEach(([type, docs]) => {
    const t = type.toLowerCase()
    if (ticketType === 'vo' && t.includes('vỏ')) {
      filtered[type] = docs
    } else if (ticketType === 'trave' && t.includes('trả về')) {
      filtered[type] = docs
    } else if (ticketType === 'xuat' && t.includes('xuất')) {
      filtered[type] = docs
    } else if (ticketType === 'nhap' && t.includes('nhập') && !t.includes('vỏ') && !t.includes('trả về')) {
      filtered[type] = docs
    }
  })
  return filtered
}

const getNhapKhoDraftKey = (xeId, type, doc) => `${xeId || ''}::${type || 'Nhập hàng'}::${doc || ''}`

// --- 4 MENU NGHIỆP VỤ: NHẬP HÀNG / XUẤT HÀNG / NHẬP VỎ / NHẬP HÀNG TRẢ VỀ ---
const activeNhapHangTab = ref(0)
const activeXuatHangTab = ref(0)
const activeNhapVoTab = ref(0)
const activeNhapTraVeTab = ref(0)

const nhapHangVehicles = computed(() => {
  return vehicles.value.filter(v =>
    v.trangThai === 1 && (
      hasChungTuType(v, 'Nhập hàng')
      || hasChungTuType(v, 'Nhập trung chuyển')
      || !!v.hasPhieuNhapHang
      || ((!v.chungTus || v.chungTus.length === 0) && (v.lyDoVaoKho || '').toLowerCase().includes('nhập'))
    )
  )
})

const xuatHangVehicles = computed(() => {
  return vehicles.value.filter(v =>
    v.trangThai === 1 && (
      hasChungTuType(v, 'Xuất hàng')
      || hasChungTuType(v, 'Xuất khách hàng')
      || hasChungTuType(v, 'Xuất trung chuyển')
      || !!v.hasPhieuXuatHang
      || ((!v.chungTus || v.chungTus.length === 0) && (v.lyDoVaoKho || '').toLowerCase().includes('xuất'))
    )
  )
})

const nhapVoVehicles = computed(() => {
  return vehicles.value.filter(v =>
    v.trangThai === 1 && (hasChungTuType(v, 'Nhập vỏ') || !!v.hasPhieuVo)
  )
})

const nhapTraVeVehicles = computed(() => {
  return vehicles.value.filter(v =>
    v.trangThai === 1 && (hasChungTuType(v, 'Nhập hàng trả về') || !!v.hasPhieuTraVe)
  )
})

const ticketMenuThemes = {
  nhaphang: {
    headerBadge: 'bg-emerald-50 text-emerald-700 border-emerald-200',
    tabActive: 'text-emerald-600 border-emerald-600',
    tabCountActive: 'bg-emerald-100 text-emerald-700',
    cardBorder: 'border-emerald-100',
    cardCorner: 'bg-emerald-50',
    timeBadge: 'bg-emerald-100 text-emerald-800',
    docBox: 'bg-emerald-50/50 border-emerald-100/70',
    docLabel: 'bg-emerald-100 text-emerald-700 border-emerald-200',
    docText: 'text-emerald-900',
    printHint: 'text-emerald-600'
  },
  xuathang: {
    headerBadge: 'bg-blue-50 text-blue-700 border-blue-200',
    tabActive: 'text-blue-600 border-blue-600',
    tabCountActive: 'bg-blue-100 text-blue-700',
    cardBorder: 'border-blue-100',
    cardCorner: 'bg-blue-50',
    timeBadge: 'bg-blue-100 text-blue-800',
    docBox: 'bg-blue-50/50 border-blue-100/70',
    docLabel: 'bg-blue-100 text-blue-700 border-blue-200',
    docText: 'text-blue-900',
    printHint: 'text-blue-600'
  },
  nhapvo: {
    headerBadge: 'bg-amber-50 text-amber-700 border-amber-200',
    tabActive: 'text-amber-600 border-amber-600',
    tabCountActive: 'bg-amber-100 text-amber-700',
    cardBorder: 'border-amber-100',
    cardCorner: 'bg-amber-50',
    timeBadge: 'bg-amber-100 text-amber-800',
    docBox: 'bg-amber-50/50 border-amber-100/70',
    docLabel: 'bg-amber-100 text-amber-700 border-amber-200',
    docText: 'text-amber-900',
    printHint: 'text-amber-600'
  },
  nhaptrave: {
    headerBadge: 'bg-purple-50 text-purple-700 border-purple-200',
    tabActive: 'text-purple-600 border-purple-600',
    tabCountActive: 'bg-purple-100 text-purple-700',
    cardBorder: 'border-purple-100',
    cardCorner: 'bg-purple-50',
    timeBadge: 'bg-purple-100 text-purple-800',
    docBox: 'bg-purple-50/50 border-purple-100/70',
    docLabel: 'bg-purple-100 text-purple-700 border-purple-200',
    docText: 'text-purple-900',
    printHint: 'text-purple-600'
  }
}

const currentTicketMenu = computed(() => {
  if (activeMenu.value === 'nhaphang') {
    const pending = nhapHangVehicles.value.filter(v => !v.hasPhieuNhapHang && !v.nhapKho_Time)
    const done = nhapHangVehicles.value.filter(v => !!v.hasPhieuNhapHang || !!v.nhapKho_Time)
    const tabsList = [
      { key: 'pending', name: 'Đang lập phiếu', vehicles: pending },
      { key: 'nhap', name: 'Phiếu cẩu hàng nhập', vehicles: done }
    ]
    return {
      menuKey: 'nhaphang',
      ticketType: 'nhap',
      title: 'Nhập Hàng',
      vehicles: nhapHangVehicles.value,
      activeTab: activeNhapHangTab.value,
      tabs: tabsList,
      activeVehicles: tabsList[activeNhapHangTab.value]?.vehicles || [],
      theme: ticketMenuThemes.nhaphang
    }
  }
  if (activeMenu.value === 'xuathang') {
    const pending = xuatHangVehicles.value.filter(v => !v.hasPhieuXuatHang && !v.xuatKho_Time)
    const done = xuatHangVehicles.value.filter(v => !!v.hasPhieuXuatHang || !!v.xuatKho_Time)
    const tabsList = [
      { key: 'pending', name: 'Đang lập phiếu', vehicles: pending },
      { key: 'xuat', name: 'Phiếu cẩu hàng xuất', vehicles: done }
    ]
    return {
      menuKey: 'xuathang',
      ticketType: 'xuat',
      title: 'Xuất Hàng',
      vehicles: xuatHangVehicles.value,
      activeTab: activeXuatHangTab.value,
      tabs: tabsList,
      activeVehicles: tabsList[activeXuatHangTab.value]?.vehicles || [],
      theme: ticketMenuThemes.xuathang
    }
  }
  if (activeMenu.value === 'nhapvo') {
    const pending = nhapVoVehicles.value.filter(v => !v.hasPhieuVo)
    const done = nhapVoVehicles.value.filter(v => !!v.hasPhieuVo)
    const tabsList = [
      { key: 'pending', name: 'Đang lập phiếu', vehicles: pending },
      { key: 'vo', name: 'Phiếu cẩu vỏ', vehicles: done }
    ]
    return {
      menuKey: 'nhapvo',
      ticketType: 'vo',
      title: 'Nhập Vỏ',
      vehicles: nhapVoVehicles.value,
      activeTab: activeNhapVoTab.value,
      tabs: tabsList,
      activeVehicles: tabsList[activeNhapVoTab.value]?.vehicles || [],
      theme: ticketMenuThemes.nhapvo
    }
  }
  if (activeMenu.value === 'nhaptrave') {
    const pending = nhapTraVeVehicles.value.filter(v => !v.hasPhieuTraVe)
    const done = nhapTraVeVehicles.value.filter(v => !!v.hasPhieuTraVe)
    const tabsList = [
      { key: 'pending', name: 'Đang lập phiếu', vehicles: pending },
      { key: 'trave', name: 'Phiếu cẩu hàng trả về', vehicles: done }
    ]
    return {
      menuKey: 'nhaptrave',
      ticketType: 'trave',
      title: 'Nhập Hàng Trả Về',
      vehicles: nhapTraVeVehicles.value,
      activeTab: activeNhapTraVeTab.value,
      tabs: tabsList,
      activeVehicles: tabsList[activeNhapTraVeTab.value]?.vehicles || [],
      theme: ticketMenuThemes.nhaptrave
    }
  }
  return null
})

const setTicketMenuTab = (menuKey, tabIndex) => {
  if (menuKey === 'nhaphang') activeNhapHangTab.value = tabIndex
  else if (menuKey === 'xuathang') activeXuatHangTab.value = tabIndex
  else if (menuKey === 'nhapvo') activeNhapVoTab.value = tabIndex
  else if (menuKey === 'nhaptrave') activeNhapTraVeTab.value = tabIndex
}

const handleTicketMenuCardClick = (xe, menuKey) => {
  if (menuKey === 'xuathang') {
    if (activeXuatHangTab.value === 1) {
      openViewLoadTicketModal(xe, 'xuat')
      return
    }
    selectedXuatKhoXe.value = xe
    showXuatKhoModal.value = true
    return
  }
  if (menuKey === 'nhaphang') {
    if (activeNhapHangTab.value === 1) {
      openViewLoadTicketModal(xe, 'nhap')
      return
    }
    nhapKhoModalMode.value = 'nhap'
    selectedNhapKhoXe.value = xe
    showNhapKhoModal.value = true
    return
  }
  if (menuKey === 'nhapvo') {
    if (activeNhapVoTab.value === 1) {
      openViewLoadTicketModal(xe, 'vo')
      return
    }
    nhapKhoModalMode.value = 'vo'
    selectedNhapKhoXe.value = xe
    showNhapKhoModal.value = true
    return
  }
  if (menuKey === 'nhaptrave') {
    if (activeNhapTraVeTab.value === 1) {
      openViewLoadTicketModal(xe, 'trave')
      return
    }
    nhapKhoModalMode.value = 'trave'
    selectedNhapKhoXe.value = xe
    showNhapKhoModal.value = true
  }
}

const tabs = [
  { name: 'Đã đăng ký', status: 0 },
  { name: 'Trong sân', status: 1 },
  { name: 'Chuẩn bị ra sân', status: 2 },
  { name: 'Đã hoàn thành', status: 3 }
]
const activeTab = ref(0)
const activeMenu = ref('dashboard')

// --- ĐIỀU CHUYỂN NỘI BỘ ---
const activeDieuChuyenTab = ref('taolenh')

const dcnbViTriDiInput = ref('')
const dcnbViTriDi = ref('')
const dcnbTonKhoList = ref([])
const dcnbLoadingTonKho = ref(false)
const dcnbDraftItems = ref([])
const dcnbViTriDenInput = ref('')
const isCreatingLenh = ref(false)

const pendingLenhDCNBList = ref([])
const loadingPendingLenhDCNB = ref(false)
const isCompletingLenh = ref(false)

const fetchDcnbTonKhoList = async () => {
  if (!dcnbViTriDiInput.value.trim() || !khohangInfo.value?.id) return
  dcnbLoadingTonKho.value = true
  try {
    const viTri = dcnbViTriDiInput.value.trim().toUpperCase()
    dcnbViTriDi.value = viTri
    const res = await $fetch(`${apiBase}/DieuChuyenNoiBo/Kho/${khohangInfo.value.id}/ViTri/${viTri}`)
    dcnbTonKhoList.value = res.map(item => ({
      ...item,
      xuatChan: 0,
      xuatLe: 0
    }))
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải tồn kho vị trí')
  } finally {
    dcnbLoadingTonKho.value = false
  }
}

const addDcnbToDraft = async () => {
  const itemsToAdd = dcnbTonKhoList.value.filter(tk => tk.xuatChan > 0 || tk.xuatLe > 0)
  if (itemsToAdd.length === 0) return

  itemsToAdd.forEach(item => {
    // Check if already in draft
    const existing = dcnbDraftItems.value.find(d => 
      d.maSanPham === item.maHang && 
      d.ngaySanXuat === item.ngaySanXuat && 
      d.hanSuDung === item.hanSuDung
    )

    if (existing) {
      existing.soLuongChan += item.xuatChan
      existing.soLuongLe += item.xuatLe
    } else {
      dcnbDraftItems.value.push({
        maSanPham: item.maHang,
        tenSanPham: item.tenSanPham,
        ngaySanXuat: item.ngaySanXuat ? item.ngaySanXuat : null,
        hanSuDung: item.hanSuDung ? item.hanSuDung : null,
        viTriDi: item.viTri,
        viTriDen: '', // To be filled before creating
        soLuongChan: item.xuatChan,
        soLuongLe: item.xuatLe,
        tonChan: item.soLuongPalletChan,
        tonLe: item.soThungLe
      })
    }
    
    // Reset inputs
    item.xuatChan = 0
    item.xuatLe = 0
  })
}

const removeDcnbDraftItem = async (index) => {
  dcnbDraftItems.value.splice(index, 1)
}

const createLenhDcnb = async () => {
  if (dcnbDraftItems.value.length === 0) return
  if (!dcnbViTriDenInput.value.trim()) {
    alert("Vui lòng nhập Vị trí chuyển đến")
    return
  }

  // Update viTriDen for all items
  const viTriDen = dcnbViTriDenInput.value.trim().toUpperCase()
  dcnbDraftItems.value.forEach(item => {
    item.viTriDen = viTriDen
  })

  isCreatingLenh.value = true
  try {
    const payload = {
      maLenh: "TEMP",
      khohangId: khohangInfo.value.id,
      nguoiTao: nhanvienInfo.value?.tnv || 'Thủ kho',
      chiTiets: dcnbDraftItems.value
    }
    await $fetch(`${apiBase}/DieuChuyenNoiBo/Create`, {
      method: 'POST',
      body: payload
    })
    
    alert('Tạo Lệnh điều chuyển nội bộ thành công!')
    // Reset form
    dcnbDraftItems.value = []
    dcnbViTriDiInput.value = ''
    dcnbViTriDi.value = ''
    dcnbTonKhoList.value = []
    dcnbViTriDenInput.value = ''
    
    // Switch to Pending tab
    activeDieuChuyenTab.value = 'dangdieuchuyen'
    fetchPendingLenhDcnb()
  } catch (err) {
    console.error(err)
    alert('Có lỗi khi tạo lệnh điều chuyển')
  } finally {
    isCreatingLenh.value = false
  }
}

const fetchPendingLenhDcnb = async () => {
  if (!khohangInfo.value?.id) return
  loadingPendingLenhDCNB.value = true
  try {
    const res = await $fetch(`${apiBase}/DieuChuyenNoiBo/Pending/${khohangInfo.value.id}`)
    pendingLenhDCNBList.value = res || []
  } catch (err) {
    console.error(err)
  } finally {
    loadingPendingLenhDCNB.value = false
  }
}

const completeLenhDcnb = async (lenh) => {
  if (!await confirm('Xác nhận hoàn thành lệnh điều chuyển nội bộ này? (Hệ thống sẽ cập nhật tồn kho)')) return
  
  isCompletingLenh.value = true
  try {
    await $fetch(`${apiBase}/DieuChuyenNoiBo/Complete/${lenh.id}?nguoiHoanThanh=${nhanvienInfo.value?.tnv}`, {
      method: 'POST'
    })
    alert('Đã hoàn thành lệnh điều chuyển nội bộ!')
    // Cập nhật trạng thái trực tiếp trên UI thay vì gọi fetchPendingLenhDcnb để giữ lệnh hiển thị
    lenh.trangThai = 'updated'
    // fetchPendingLenhDcnb()
  } catch (err) {
    console.error(err)
    alert(err.data || 'Có lỗi khi hoàn thành lệnh')
  } finally {
    isCompletingLenh.value = false
  }
}

const printLenhDcnb = async (lenh) => {
  const printWindow = window.open('', '_blank')
  if (!printWindow) return

  let rowsHtml = ''
  lenh.chiTiets.forEach((item, index) => {
    rowsHtml += `
      <tr>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: center;">${index + 1}</td>
        <td style="border: 1px solid #ddd; padding: 8px;">${item.maSanPham}</td>
        <td style="border: 1px solid #ddd; padding: 8px;">${item.tenSanPham}</td>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: center;">${item.ngaySanXuat ? new Date(item.ngaySanXuat).toLocaleDateString('vi-VN') : ''}</td>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: center;">${item.hanSuDung ? new Date(item.hanSuDung).toLocaleDateString('vi-VN') : ''}</td>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: center;">${item.viTriDi}</td>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: center;">${item.viTriDen}</td>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: right;">${item.soLuongChan}</td>
        <td style="border: 1px solid #ddd; padding: 8px; text-align: right;">${item.soLuongLe}</td>
      </tr>
    `
  })

  const html = `
    <html>
      <head>
        <title>Phiếu lệnh điều chuyển nội bộ</title>
        <style>
          body { font-family: Arial, sans-serif; padding: 20px; }
          h2 { text-align: center; margin-bottom: 20px; }
          .header-info { margin-bottom: 20px; display: flex; justify-content: space-between; }
          table { width: 100%; border-collapse: collapse; margin-bottom: 30px; }
          th { border: 1px solid #ddd; padding: 8px; background-color: #f5f5f5; text-align: center; }
          .signature { display: flex; justify-content: space-around; margin-top: 50px; }
          .signature div { text-align: center; }
        </style>
      </head>
      <body>
        <h2>PHIẾU LỆNH ĐIỀU CHUYỂN NỘI BỘ</h2>
        <div class="header-info">
          <div>
            <p><strong>Mã lệnh:</strong> ${lenh.maLenh}</p>
            <p><strong>Ngày tạo:</strong> ${new Date(lenh.thoiGianTao).toLocaleString('vi-VN')}</p>
          </div>
          <div>
            <p><strong>Người tạo:</strong> ${lenh.nguoiTao}</p>
            <p><strong>Kho:</strong> ${khohangInfo.value?.tenKho}</p>
          </div>
        </div>
        
        <table>
          <thead>
            <tr>
              <th>STT</th>
              <th>Mã Hàng</th>
              <th>Tên Hàng</th>
              <th>NSX</th>
              <th>HSD</th>
              <th>Vị trí đi</th>
              <th>Vị trí đến</th>
              <th>Chẵn</th>
              <th>Lẻ</th>
            </tr>
          </thead>
          <tbody>
            ${rowsHtml}
          </tbody>
        </table>

        <div class="signature">
          <div>
            <p><strong>Người lập phiếu</strong></p>
            <p>(Ký, ghi rõ họ tên)</p>
          </div>
          <div>
            <p><strong>Thủ kho</strong></p>
            <p>(Ký, ghi rõ họ tên)</p>
          </div>
          <div>
            <p><strong>Người vận chuyển</strong></p>
            <p>(Ký, ghi rõ họ tên)</p>
          </div>
        </div>
      </body>
    </html>
  `

  printWindow.document.write(html)
  printWindow.document.close()
  setTimeout(() => {
    printWindow.print()
  }, 500)
}


const hasPermission = (code) => {
  if (!nhanvienInfo.value?.permissions) return false
  const perms = nhanvienInfo.value.permissions.split(',').map(p => p.trim())
  return perms.includes(code)
}

const isBaoVe = computed(() => hasPermission('BaoVe'))
const isThuKho = computed(() => hasPermission('ThuKho'))

const showDashboardActionColumn = computed(() => {
  if (activeTab.value === 0) return isBaoVe.value
  if (activeTab.value === 1) return isThuKho.value || isBaoVe.value
  if (activeTab.value === 2) return isBaoVe.value
  return false
})

const totalVehicles = computed(() => vehicles.value.length)
const checkedVehicles = computed(() => vehicles.value.filter(v => v.baoVeKiemTra_Time).length)
const checkedPercentage = computed(() => {
  if (totalVehicles.value === 0) return 0
  return Math.round((checkedVehicles.value / totalVehicles.value) * 100)
})

const showAuditModal = ref(false)
const selectedAuditXe = ref(null)

const showRejectModal = ref(false)
const rejectXeId = ref(null)
const rejectReason = ref('')
const isRejecting = ref(false)

const openRejectModal = (xe) => {
  rejectXeId.value = xe.id
  rejectReason.value = ''
  showRejectModal.value = true
}

const submitRejectDangKy = async () => {
  if (!rejectReason.value.trim()) {
    alert('Vui lòng nhập lý do từ chối!')
    return
  }
  
  isRejecting.value = true
  try {
    await $fetch(`${apiBase}/Danhsachxetrongkho/reject-dangky/${rejectXeId.value}`, {
      method: 'POST',
      body: { reason: rejectReason.value }
    })
    
    showRejectModal.value = false
    await fetchData()
  } catch (err) {
    console.error('Error rejecting:', err)
    const errorMsg = err.response?._data?.message || err.message || 'Có lỗi xảy ra khi từ chối chuyến xe.'
    alert(errorMsg)
  } finally {
    isRejecting.value = false
  }
}

// Xuat Kho Modals State
const showXuatKhoModal = ref(false)
const selectedXuatKhoXe = ref(null)

const showXuatKhoSTOModal = ref(false)
const selectedXuatKhoType = ref('STO')
const currentLoaiNhapXuat = ref('Thành phẩm')
const currentLoaiNhapKho = ref('Thành phẩm')
const selectedTraVeLyDo = ref('')
const selectedTraVeKhachHang = ref('')
const isNhapVoFlow = ref(false)
const selectedXuatKhoDoc = ref('')
const xuatKhoActiveTab = ref('xuatKho')
const draftLoadTickets = ref({})

const productsList = ref([])
const selectedProductIdForXuatKho = ref('')
const selectedProductForXuatKho = computed(() => {
  return productsList.value.find(p => p.maSanPham === selectedProductIdForXuatKho.value)
})
const tonKhoList = ref([])
const loadingTonKho = ref(false)

const getProductByCode = (maSanPham) => {
  if (!maSanPham) return null
  return productsList.value.find(p => p.maSanPham === maSanPham) || null
}

const getDonViTinhForProduct = (product, loaiNhapXuat = '') => {
  if (product?.donViTinh && String(product.donViTinh).trim()) {
    return String(product.donViTinh).trim()
  }
  if (product?.loaiSanPham === 'Vỏ' || String(loaiNhapXuat || '').toLowerCase().includes('vỏ')) {
    return 'Két/Cái/Pallet'
  }
  return 'Két/Thùng'
}

const splitQuantityByDinhLuong = (total, dinhLuong) => {
  const qty = Math.trunc(Number(total) || 0)
  const dl = Math.trunc(Number(dinhLuong) || 0)
  if (dl > 0) {
    return {
      chan: Math.trunc(qty / dl),
      le: qty % dl
    }
  }
  return {
    chan: 0,
    le: qty
  }
}

const computeTotalQuantity = (soLuong, chan, le, dinhLuong) => {
  const sl = Number(soLuong)
  if (soLuong !== null && soLuong !== undefined && soLuong !== '' && !Number.isNaN(sl) && sl !== 0) {
    return Math.trunc(sl)
  }
  const c = Math.trunc(Number(chan) || 0)
  const l = Math.trunc(Number(le) || 0)
  const dl = Math.trunc(Number(dinhLuong) || 0)
  return dl > 0 ? (c * dl + l) : (c + l)
}

const getPhatSinhSoLuong = (item) => {
  const sp = getProductByCode(item?.maSanPham)
  return computeTotalQuantity(item?.soLuong, item?.soLuongChan, item?.soLuongLe, sp?.dinhLuong)
}

const getPhatSinhDonViTinh = (item) => {
  const sp = getProductByCode(item?.maSanPham)
  if (item?.donViTinh && item.donViTinh !== 'Két/Thùng' && item.donViTinh !== 'Két/Cái/Pallet') {
    return item.donViTinh
  }
  if (sp?.donViTinh && String(sp.donViTinh).trim()) {
    return String(sp.donViTinh).trim()
  }
  if (item?.donViTinh) return item.donViTinh
  return getDonViTinhForProduct(sp, item?.loaiNhapXuat)
}

const getPhatSinhChanLe = (item) => {
  const sp = getProductByCode(item?.maSanPham)
  const total = getPhatSinhSoLuong(item)
  if (sp?.dinhLuong > 0) {
    return splitQuantityByDinhLuong(total, sp.dinhLuong)
  }
  return {
    chan: item?.soLuongChan || 0,
    le: item?.soLuongLe || total
  }
}

const xuatKhoCurrentDonViTinh = computed(() => {
  return getDonViTinhForProduct(selectedProductForXuatKho.value, currentLoaiNhapXuat.value)
})

const mapXuatKhoTamItem = (x) => {
  const sp = getProductByCode(x.maSanPham)
  const dl = sp?.dinhLuong || 0
  const total = computeTotalQuantity(x.soLuong, x.soLuongChan, x.soLuongLe, dl)
  const split = dl > 0 ? splitQuantityByDinhLuong(total, dl) : { chan: x.soLuongChan || 0, le: x.soLuongLe || total }
  return {
    id: x.id,
    maHang: x.maSanPham,
    tenSanPham: x.tenSanPham,
    viTri: x.viTri,
    hanSuDung: x.hanSuDung,
    ngaySanXuat: x.ngaySanXuat,
    xuatSoLuong: total,
    donViTinh: (x.donViTinh && x.donViTinh !== 'Két/Thùng' && x.donViTinh !== 'Két/Cái/Pallet')
      ? x.donViTinh
      : getDonViTinhForProduct(sp, currentLoaiNhapXuat.value),
    xuatChan: split.chan,
    xuatLe: split.le,
    khohangId: x.khohangId
  }
}

const sortTonKhoKey = ref('')
const sortTonKhoAsc = ref(true)

const handleSortTonKho = async (key) => {
  if (sortTonKhoKey.value === key) {
    sortTonKhoAsc.value = !sortTonKhoAsc.value
  } else {
    sortTonKhoKey.value = key
    sortTonKhoAsc.value = true
  }
  
  tonKhoList.value.sort((a, b) => {
    let valA = a[key]
    let valB = b[key]
    
    if (key === 'ngaySanXuat' || key === 'hanSuDung') {
      valA = valA ? new Date(valA).getTime() : 0
      valB = valB ? new Date(valB).getTime() : 0
    }
    
    if (valA < valB) return sortTonKhoAsc.value ? -1 : 1
    if (valA > valB) return sortTonKhoAsc.value ? 1 : -1
    return 0
  })
}

const showXuatKhoProductDropdown = ref(false)
const selectedXuatKhoProductIndex = ref(-1)
const xuatKhoDropdownList = ref(null)
const xuatKhoSearchQuery = ref('')
// --- VIEW LOAD TICKET ---
const showViewLoadTicketModal = ref(false)
const viewLoadTicketData = ref({
  xe: null,
  ticketType: 'xuat',
  items: []
})

const viewLoadTicketMeta = computed(() => {
  const type = viewLoadTicketData.value.ticketType
  if (type === 'vo') {
    return {
      title: 'Phiếu cẩu vỏ',
      detailHeading: 'Chi tiết vỏ cất vào các vị trí',
      emptyText: 'Không có dữ liệu nhập vỏ.',
      docLabel: 'Chứng từ nhập vỏ'
    }
  }
  if (type === 'trave') {
    return {
      title: 'Phiếu cẩu hàng trả về',
      detailHeading: 'Chi tiết hàng trả về cất vào các vị trí',
      emptyText: 'Không có dữ liệu hàng trả về.',
      docLabel: 'Chứng từ hàng trả về'
    }
  }
  if (type === 'nhap') {
    return {
      title: 'Phiếu cẩu hàng nhập',
      detailHeading: 'Chi tiết hàng cất vào các vị trí',
      emptyText: 'Không có dữ liệu nhập hàng.',
      docLabel: 'Chứng từ nhập hàng'
    }
  }
  return {
    title: 'Phiếu cẩu hàng xuất',
    detailHeading: 'Chi tiết hàng lấy tại các vị trí',
    emptyText: 'Không có dữ liệu xuất hàng.',
    docLabel: 'Chứng từ xuất hàng'
  }
})

const viewLoadTicketDocsText = computed(() => {
  const items = viewLoadTicketData.value.items || []
  const docsFromItems = Array.from(new Set(
    items.map(i => i.soShipment || i.soSTO).filter(Boolean)
  ))
  if (docsFromItems.length > 0) return docsFromItems.join(', ')

  const xe = viewLoadTicketData.value.xe
  if (!xe?.chungTus?.length) return ''
  const grouped = getChungTusForMenu(xe.chungTus, viewLoadTicketData.value.ticketType)
  return Object.values(grouped).flat().join(', ')
})

const viewLoadTicketTraVeInfo = computed(() => {
  if (viewLoadTicketData.value.ticketType !== 'trave') return ''
  const xe = viewLoadTicketData.value.xe
  const details = xe?.traVeDetails || []
  if (details.length === 0) return ''
  const parts = details.map(d => {
    const info = []
    if (d.lyDoTraVe) info.push(`Loại trả về: ${d.lyDoTraVe}`)
    if (d.maKhachHang) info.push(`Mã KH: ${d.maKhachHang}`)
    return info.join(' | ')
  }).filter(Boolean)
  return Array.from(new Set(parts)).join(' • ')
})

const openViewLoadTicketModal = async (xe, ticketType = null) => {
  try {
    if (productsList.value.length === 0) {
      await fetchProducts()
    }
    const resolvedType = ticketType || ((xe.lyDoVaoKho && xe.lyDoVaoKho.toLowerCase().includes('nhập')) ? 'nhap' : 'xuat')
    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/BySothe`, {
      params: { sothe: xe.sothe, xeId: xe.id, ticketType: resolvedType }
    })
    viewLoadTicketData.value.xe = xe
    viewLoadTicketData.value.ticketType = resolvedType
    viewLoadTicketData.value.items = res || []
    showViewLoadTicketModal.value = true
  } catch (err) {
    alert('Không thể tải phiếu cẩu hàng!')
  }
}

const computedViewLoadTicketItemsGrouped = computed(() => {
  const grouped = {}
  viewLoadTicketData.value.items.forEach(item => {
    const key = `${item.maSanPham}_${item.viTri}`
    const sp = getProductByCode(item.maSanPham)
    const qty = getPhatSinhSoLuong(item)
    const dvt = getPhatSinhDonViTinh(item)
    if (!grouped[key]) {
      grouped[key] = {
        id: item.id || key,
        maSanPham: item.maSanPham,
        tenSanPham: item.tenSanPham,
        viTri: item.viTri,
        dinhLuong: sp?.dinhLuong || 0,
        donViTinh: dvt,
        soLuong: 0,
        soLuongChan: 0,
        soLuongLe: 0
      }
    }
    grouped[key].soLuong += qty
    if (grouped[key].dinhLuong > 0) {
      const split = splitQuantityByDinhLuong(grouped[key].soLuong, grouped[key].dinhLuong)
      grouped[key].soLuongChan = split.chan
      grouped[key].soLuongLe = split.le
    } else {
      grouped[key].soLuongChan += (item.soLuongChan || 0)
      grouped[key].soLuongLe += (item.soLuongLe || 0)
    }
  })
  return Object.values(grouped).sort((a, b) => a.maSanPham.localeCompare(b.maSanPham) || a.viTri.localeCompare(b.viTri))
})

const computedViewLoadTicketSummary = computed(() => {
  const summary = {}
  viewLoadTicketData.value.items.forEach(item => {
    const sp = getProductByCode(item.maSanPham)
    const qty = getPhatSinhSoLuong(item)
    const dvt = getPhatSinhDonViTinh(item)
    if (!summary[item.maSanPham]) {
      summary[item.maSanPham] = {
        tenSanPham: item.tenSanPham,
        dinhLuong: sp?.dinhLuong || 0,
        donViTinh: dvt,
        tongSoLuong: 0,
        tongChan: 0,
        tongLe: 0
      }
    }
    summary[item.maSanPham].tongSoLuong += qty
    if (summary[item.maSanPham].dinhLuong > 0) {
      const split = splitQuantityByDinhLuong(summary[item.maSanPham].tongSoLuong, summary[item.maSanPham].dinhLuong)
      summary[item.maSanPham].tongChan = split.chan
      summary[item.maSanPham].tongLe = split.le
    } else {
      summary[item.maSanPham].tongChan += (item.soLuongChan || 0)
      summary[item.maSanPham].tongLe += (item.soLuongLe || 0)
    }
  })
  return summary
})

const printTicket = async () => {
  const printContents = document.getElementById('print-load-ticket').innerHTML;
  const printWindow = window.open('', '_blank', 'width=800,height=600');
  printWindow.document.write(`
    <html>
      <head>
        <title>In ${viewLoadTicketMeta.value.title}</title>
        <style>
          body { font-family: Arial, sans-serif; padding: 20px; color: #333; }
          h2 { margin-bottom: 5px; }
          p { margin-top: 0; color: #555; }
          table { width: 100%; border-collapse: collapse; margin-bottom: 30px; margin-top: 10px; }
          th, td { border: 1px solid #ddd; padding: 10px; text-align: left; font-size: 14px; }
          th { background-color: #f8f9fa; font-weight: bold; }
          h3 { margin-bottom: 0; padding-bottom: 5px; border-bottom: 2px solid #eee; }
          .text-right { text-align: right; }
          .text-center { text-align: center; }
          .font-bold { font-weight: bold; }
          .font-black { font-weight: 900; }
          button { display: none !important; }
        </style>
      </head>
      <body>
        ${printContents}
      </body>
    </html>
  `);
  printWindow.document.close();
  setTimeout(() => {
    printWindow.print();
    printWindow.close();
  }, 250);
}

// --- XUẤT KHO ---
const openXuatKhoSTOModal = async (sto) => {
  await initXuatKhoDocModal(sto, 'STO')
}

const closeXuatKhoSTOModal = async () => {
  showXuatKhoSTOModal.value = false
}

const closeXuatKhoModal = async () => {
  try {
    const docs = selectedXuatKhoXe.value?.shipments || selectedXuatKhoXe.value?.stOs || selectedXuatKhoXe.value?.stos || []
    const mnv = nhanvienInfo.value?.mnv
    if (mnv) {
      for (const doc of docs) {
        await $fetch(`${apiBase}/XuatKhoTams/Clear?soChungTu=${doc}&maNhanVien=${mnv}`, {
          method: 'POST'
        })
        draftLoadTickets.value[doc] = []
      }
    }
  } catch (err) {
    console.error(err)
  }
  showXuatKhoModal.value = false
}

const nhapKhoViTriSearchQuery = ref('')
const selectedNhapKhoViTri = ref('')
const showNhapKhoViTriDropdown = ref(false)
const selectedNhapKhoViTriIndex = ref(-1)
const nhapKhoViTriDropdownList = ref(null)
const nhapKhoQuantityInput = ref(null)

const filteredNhapKhoViTri = computed(() => {
  if (layoutItems.value.length === 0) return []
  const locations = layoutItems.value.filter(item => {
    const isLocal = !item.elementType || item.elementType === 'local'
    const isNotLine = item.maLocal && !item.maLocal.startsWith('LINE_')
    return isLocal && isNotLine
  })
  
  if (!nhapKhoViTriSearchQuery.value) return locations.slice(0, 50)
  
  const query = nhapKhoViTriSearchQuery.value.trim().toLowerCase()
  return locations.filter(vt => {
    return (vt.maLocal && vt.maLocal.toLowerCase().includes(query)) ||
           (vt.ghiChu && vt.ghiChu.toLowerCase().includes(query))
  }).slice(0, 50)
})

const selectNhapKhoViTri = async (maLocal) => {
  selectedNhapKhoViTri.value = maLocal
  nhapKhoViTriSearchQuery.value = maLocal
  showNhapKhoViTriDropdown.value = false
  selectedNhapKhoViTriIndex.value = -1
}

const onNhapKhoViTriInput = async (e) => {
  nhapKhoViTriSearchQuery.value = e.target.value
  selectedNhapKhoViTri.value = '' 
  showNhapKhoViTriDropdown.value = true
  selectedNhapKhoViTriIndex.value = -1
}

const onNhapKhoViTriFocus = async () => {
  if (layoutItems.value.length === 0) fetchLayout()
  showNhapKhoViTriDropdown.value = true
  selectedNhapKhoViTriIndex.value = -1
}

const handleNhapKhoViTriBlur = async () => {
  setTimeout(() => {
    showNhapKhoViTriDropdown.value = false
  }, 200)
}

const onNhapKhoViTriArrowDown = async () => {
  if (!showNhapKhoViTriDropdown.value || filteredNhapKhoViTri.value.length === 0) return
  if (selectedNhapKhoViTriIndex.value < filteredNhapKhoViTri.value.length - 1) {
    selectedNhapKhoViTriIndex.value++
    scrollToViTriItem()
  }
}

const onNhapKhoViTriArrowUp = async () => {
  if (!showNhapKhoViTriDropdown.value || filteredNhapKhoViTri.value.length === 0) return
  if (selectedNhapKhoViTriIndex.value > 0) {
    selectedNhapKhoViTriIndex.value--
    scrollToViTriItem()
  }
}

const onNhapKhoViTriEnter = async () => {
  if (showNhapKhoViTriDropdown.value && selectedNhapKhoViTriIndex.value >= 0 && selectedNhapKhoViTriIndex.value < filteredNhapKhoViTri.value.length) {
    selectNhapKhoViTri(filteredNhapKhoViTri.value[selectedNhapKhoViTriIndex.value].maLocal)
    setTimeout(() => {
      nhapKhoQuantityInput.value?.focus()
    }, 50)
  }
}

const scrollToViTriItem = async () => {
  if (!nhapKhoViTriDropdownList.value) return
  const list = nhapKhoViTriDropdownList.value.querySelector('ul')
  if (!list) return
  const items = list.children
  if (selectedNhapKhoViTriIndex.value >= 0 && selectedNhapKhoViTriIndex.value < items.length) {
    items[selectedNhapKhoViTriIndex.value].scrollIntoView({ block: 'nearest' })
  }
}

// --- ĐẾM KHO STATE & LOGIC ---
const activeDemKhoTab = ref('sodo')
const showDemKhoModal = ref(false)
const isSubmittingDemKho = ref(false)

const currentCountSession = ref([]) // Bảng tạm lưu các vị trí đã đếm trong phiên
const demKhoData = ref({ viTri: '', chiTiets: [], ghiChu: '' })

// Manual vị trí Go
const demKhoViTriSearchQuery = ref('')
const showDemKhoViTriDropdown = ref(false)
const selectedDemKhoViTriIndex = ref(-1)
const demKhoViTriDropdownList = ref(null)

const availableDemKhoViTriList = computed(() => {
  return layoutItems.value
    .filter(i => i.elementType !== 'line' && i.elementType !== 'text' && !i.maLocal.startsWith('LINE_'))
})

const filteredDemKhoViTri = computed(() => {
  const q = demKhoViTriSearchQuery.value.trim().toLowerCase()
  if (!q) return availableDemKhoViTriList.value.slice(0, 50)
  return availableDemKhoViTriList.value.filter(v => v.maLocal.toLowerCase().includes(q)).slice(0, 50)
})

const onDemKhoViTriInput = (e) => {
  demKhoViTriSearchQuery.value = e.target.value.toUpperCase()
  showDemKhoViTriDropdown.value = true
  selectedDemKhoViTriIndex.value = -1
}

const onDemKhoViTriFocus = () => {
  showDemKhoViTriDropdown.value = true
}

const handleDemKhoViTriBlur = () => {
  setTimeout(() => {
    showDemKhoViTriDropdown.value = false
  }, 200)
}

const selectDemKhoViTri = (maLocal) => {
  demKhoViTriSearchQuery.value = maLocal
  showDemKhoViTriDropdown.value = false
  selectedDemKhoViTriIndex.value = -1
}

const onDemKhoViTriArrowDown = () => {
  if (selectedDemKhoViTriIndex.value < filteredDemKhoViTri.value.length - 1) {
    selectedDemKhoViTriIndex.value++
    scrollDemKhoViTriItem()
  }
}

const onDemKhoViTriArrowUp = () => {
  if (selectedDemKhoViTriIndex.value > 0) {
    selectedDemKhoViTriIndex.value--
    scrollDemKhoViTriItem()
  }
}

const onDemKhoViTriEnter = () => {
  if (selectedDemKhoViTriIndex.value > -1 && filteredDemKhoViTri.value[selectedDemKhoViTriIndex.value]) {
    selectDemKhoViTri(filteredDemKhoViTri.value[selectedDemKhoViTriIndex.value].maLocal)
  }
}

const scrollDemKhoViTriItem = () => {
  setTimeout(() => {
    if (demKhoViTriDropdownList.value) {
      const activeItem = demKhoViTriDropdownList.value.querySelector('.bg-blue-100')
      if (activeItem) {
        activeItem.scrollIntoView({ block: 'nearest', behavior: 'smooth' })
      }
    }
  }, 50)
}

const onDemKhoManualGo = () => {
  const viTri = demKhoViTriSearchQuery.value.trim().toUpperCase()
  if (!viTri) {
    alert('Vui lòng nhập hoặc chọn vị trí')
    return
  }
  const exist = availableDemKhoViTriList.value.find(v => v.maLocal === viTri)
  if (!exist) {
    alert('Vị trí này không tồn tại trong sơ đồ kho!')
    return
  }
  onDemKhoLayoutElementDblClick({ maLocal: viTri, elementType: 'rect' })
  demKhoViTriSearchQuery.value = ''
}

// Modal thêm sản phẩm ngoài danh mục
const showAddProductModal = ref(false)
const addProductForm = ref({
  maSanPham: '',
  ngaySanXuat: '',
  hanSuDung: '',
  ghiChu: ''
})

const addDaysToDate = (dateStr, days) => {
  if (!dateStr || !days || Number(days) <= 0) return ''
  const parts = String(dateStr).split('T')[0].split('-').map(Number)
  if (parts.length !== 3 || parts.some(isNaN)) return ''
  const date = new Date(Date.UTC(parts[0], parts[1] - 1, parts[2]))
  date.setUTCDate(date.getUTCDate() + Number(days))
  return date.toISOString().split('T')[0]
}

const selectedAddProductForDemKho = computed(() => {
  if (!addProductForm.value.maSanPham) return null
  const q = String(addProductForm.value.maSanPham).trim().toLowerCase()
  return productsList.value.find(p => p.maSanPham.toLowerCase() === q) || null
})

watch([() => addProductForm.value.ngaySanXuat, selectedAddProductForDemKho], ([newNsx, sp]) => {
  if (newNsx && sp?.shelfLife > 0) {
    addProductForm.value.hanSuDung = addDaysToDate(newNsx, sp.shelfLife)
  }
})

const getChenhLechColor = (val) => {
  if (val === 0) return 'text-slate-600'
  return val > 0 ? 'text-rose-600 font-bold' : 'text-emerald-600 font-bold'
}

const getProductName = (ma) => {
  const p = productsList.value.find(x => x.maSanPham === ma)
  return p ? p.tenSanPham : ''
}

const onDemKhoLayoutElementDblClick = async (item) => {
  if (item.elementType !== 'line' && !item.maLocal.startsWith('LINE_') && item.elementType !== 'text') {
    loadingLayout.value = true
    try {
      if (productsList.value.length === 0) {
        await fetchProducts()
      }
      const viTri = item.maLocal.toUpperCase()
      const res = await $fetch(`${apiBase}/DieuChuyenNoiBo/Kho/${khohangInfo.value.id}/ViTri/${viTri}`)
      
      // Lấy danh sách tồn kho thực tế
      let chiTiets = res.map(tk => ({
        maSanPham: tk.maHang,
        tenSanPham: tk.tenSanPham,
        ngaySanXuat: tk.ngaySanXuat,
        hanSuDung: tk.hanSuDung,
        tonChanHienTai: tk.soLuongPalletChan,
        tonLeHienTai: tk.soThungLe,
        soDemChan: tk.soLuongPalletChan,
        soDemLe: tk.soThungLe,
        ghiChu: ''
      }))

      // Gộp với dữ liệu đã lưu trong bảng tạm (nếu có)
      const existingSession = currentCountSession.value.find(s => s.viTri === viTri)
      let sessionGhiChu = ''
      if (existingSession) {
        sessionGhiChu = existingSession.ghiChu
        // Cập nhật lại số đếm từ session, thêm các sản phẩm ngoài danh mục
        existingSession.chiTiets.forEach(sessionCt => {
          const matchIndex = chiTiets.findIndex(c => c.maSanPham === sessionCt.maSanPham && c.ngaySanXuat === sessionCt.ngaySanXuat && c.hanSuDung === sessionCt.hanSuDung)
          if (matchIndex !== -1) {
            chiTiets[matchIndex].soDemChan = sessionCt.soDemChan
            chiTiets[matchIndex].soDemLe = sessionCt.soDemLe
            chiTiets[matchIndex].ghiChu = sessionCt.ghiChu
          } else {
            // Sản phẩm ngoài danh mục đã thêm trước đó
            chiTiets.push({
              ...sessionCt,
              tonChanHienTai: 0,
              tonLeHienTai: 0
            })
          }
        })
      }

      demKhoData.value = {
        khohangId: khohangInfo.value.id,
        viTri: viTri,
        nguoiDem: nhanvienInfo.value?.tnv || 'Thủ kho',
        ghiChu: sessionGhiChu,
        chiTiets: chiTiets
      }
      showDemKhoModal.value = true
    } catch (err) {
      console.error(err)
      alert('Lỗi khi tải tồn kho của vị trí này')
    } finally {
      loadingLayout.value = false
    }
  }
}

const handleAddProductToDemKho = () => {
  if (!addProductForm.value.maSanPham) {
    alert('Vui lòng chọn Mã sản phẩm')
    return
  }
  if (!addProductForm.value.ngaySanXuat || !addProductForm.value.hanSuDung) {
    alert('Vui lòng nhập Ngày sản xuất và Hạn sử dụng (Bắt buộc)')
    return
  }
  
  const tenSP = getProductName(addProductForm.value.maSanPham) || 'Sản phẩm mới'
  
  demKhoData.value.chiTiets.push({
    maSanPham: addProductForm.value.maSanPham,
    tenSanPham: tenSP,
    ngaySanXuat: addProductForm.value.ngaySanXuat,
    hanSuDung: addProductForm.value.hanSuDung,
    tonChanHienTai: 0,
    tonLeHienTai: 0,
    soDemChan: 0,
    soDemLe: 0,
    ghiChu: addProductForm.value.ghiChu
  })
  
  showAddProductModal.value = false
  addProductForm.value = { maSanPham: '', ngaySanXuat: '', hanSuDung: '', ghiChu: '' }
}

const submitDemKho = async () => {
  if (!demKhoData.value || !demKhoData.value.chiTiets || demKhoData.value.chiTiets.length === 0) return
  
  const dataToSave = JSON.parse(JSON.stringify(demKhoData.value))
  dataToSave.nguoiDem = nhanvienInfo.value?.tnv || 'Thủ kho'
  dataToSave.trangThai = 'Bảng tạm'
  dataToSave.nguoiDuyet = ''
  if (!dataToSave.ghiChu) dataToSave.ghiChu = ''
  
  dataToSave.chiTiets.forEach(ct => {
    if (!ct.ghiChu) ct.ghiChu = ''
    // Đảm bảo lọc sạch các giá trị ngày trống/không hợp lệ để Backend không báo lỗi
    if (!ct.ngaySanXuat || ct.ngaySanXuat === '' || ct.ngaySanXuat === 'Invalid Date') {
      ct.ngaySanXuat = null
    }
    if (!ct.hanSuDung || ct.hanSuDung === '' || ct.hanSuDung === 'Invalid Date') {
      ct.hanSuDung = null
    }
  })
  
  try {
    await $fetch(`${apiBase}/DemKho/Tam/Save`, {
      method: 'POST',
      body: dataToSave
    })
    
    // Tải lại bảng tạm để cập nhật cho người dùng
    await fetchDemKhoTam()
    showDemKhoModal.value = false
    
  } catch (err) {
    console.error(err)
    
    // Xử lý thông báo chi tiết khi Backend trả về lỗi Validation (400 Bad Request)
    let errorMessage = 'Có lỗi khi lưu bảng tạm vào Server'
    if (err.data && err.data.errors) {
      // Đọc các trường lỗi chi tiết từ ModelState/validation của .NET
      const errorDetails = []
      for (const [key, value] of Object.entries(err.data.errors)) {
        const fieldName = key.split('.').pop()
        const messages = Array.isArray(value) ? value.join(', ') : value
        errorDetails.push(`- ${fieldName}: ${messages}`)
      }
      errorMessage = `Lỗi dữ liệu nhập vào không hợp lệ:\n${errorDetails.join('\n')}`
    } else if (err.data?.title) {
      errorMessage = err.data.title
    } else if (err.data?.message) {
      errorMessage = err.data.message
    } else if (typeof err.data === 'string') {
      errorMessage = err.data
    }
    
    alert(errorMessage)
  }
}

const viewPhieuDemKho = (phieu) => {
  demKhoData.value = JSON.parse(JSON.stringify(phieu))
  showDemKhoModal.value = true
}

const submitCountSession = async () => {
  if (currentCountSession.value.length === 0) return
  if (!confirm('Bạn có chắc chắn muốn HOÀN THÀNH TẤT CẢ dữ liệu trong phiên đếm này và gửi duyệt?')) return
  
  isSubmittingDemKho.value = true
  try {
    await $fetch(`${apiBase}/DemKho/Tam/Complete/${khohangInfo.value.id}?nguoiHoanThanh=${encodeURIComponent(nhanvienInfo.value?.tnv || '')}`, {
      method: 'POST'
    })
    
    alert('Đã hoàn thành phiên đếm kho và gửi chờ duyệt!')
    await fetchDemKhoTam() // Clear local view
    activeDemKhoTab.value = 'sodo' // Quay về sơ đồ
  } catch (err) {
    console.error(err)
    alert(err.data?.title || (err.data && typeof err.data === 'object' ? JSON.stringify(err.data) : err.data) || 'Có lỗi khi gửi hoàn thành phiên đếm')
  } finally {
    isSubmittingDemKho.value = false
  }
}

const exportDemKhoExcel = () => {
  if (currentCountSession.value.length === 0) return
  
  const dataToExport = []
  currentCountSession.value.forEach(phieu => {
    phieu.chiTiets.forEach(ct => {
      dataToExport.push({
        'Vị trí': phieu.viTri,
        'Mã Hàng': ct.maSanPham,
        'Tên Sản Phẩm': ct.tenSanPham,
        'Ngày Sản Xuất': ct.ngaySanXuat ? formatDate(ct.ngaySanXuat) : '',
        'Hạn Sử Dụng': ct.hanSuDung ? formatDate(ct.hanSuDung) : '',
        'Tồn Chẵn Hiện Tại': ct.tonChanHienTai,
        'Tồn Lẻ Hiện Tại': ct.tonLeHienTai,
        'Số Đếm Chẵn': ct.soDemChan,
        'Số Đếm Lẻ': ct.soDemLe,
        'Chênh Lệch Chẵn': ct.chenhLechChan,
        'Chênh Lệch Lẻ': ct.chenhLechLe,
        'Ghi Chú': ct.ghiChu || '',
        'Ghi Chú Phiếu': phieu.ghiChu || ''
      })
    })
  })
  
  const ws = XLSX.utils.json_to_sheet(dataToExport)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, "KiemDem")
  XLSX.writeFile(wb, `KiemDem_${khohangInfo.value?.name || 'Kho'}_${new Date().toISOString().slice(0,10)}.xlsx`)
}

// Layout Nhập kho state
const showNhapKhoLayoutModal = ref(false)
const showLocationListModal = ref(false)
const locationListSearch = ref('')
const locationListOnlySameProduct = ref(false)
const locationListSortMode = ref('smart') // 'smart' (Cùng SP -> DOD -> Vị trí) | 'vitri'
const selectedLayoutViTri = ref('')
const layoutModalTarget = ref('nhapkho')
const nhapKhoQuantity = ref(0)
const nhapKhoNgaySanXuat = ref('')
const nhapKhoHanSuDung = ref('')

const openLayoutModalFor = async (target) => {
  layoutModalTarget.value = target
  hoveredLayoutModalItem.value = null
  showNhapKhoLayoutModal.value = true
  selectedLayoutViTri.value = ''
  await fetchLayout()
}

const openLocationListModalFor = async (target) => {
  layoutModalTarget.value = target
  locationListSearch.value = ''
  locationListOnlySameProduct.value = false
  locationListSortMode.value = 'smart'
  showLocationListModal.value = true
  await fetchLayout()
}

const applySelectedLocation = (maLocal) => {
  if (!maLocal) return
  if (layoutModalTarget.value === 'nhapkho') {
    selectedNhapKhoViTri.value = maLocal
    nhapKhoViTriSearchQuery.value = maLocal
  } else if (layoutModalTarget.value === 'dcnb_di') {
    dcnbViTriDiInput.value = maLocal
    fetchDcnbTonKhoList()
  } else if (layoutModalTarget.value === 'dcnb_den') {
    dcnbViTriDenInput.value = maLocal
  }
  showNhapKhoLayoutModal.value = false
  showLocationListModal.value = false
}

const filteredLocationListRows = computed(() => {
  const targetProd = activeLayoutModalProduct.value
  const targetCode = targetProd?.maSanPham ? String(targetProd.maSanPham).trim().toUpperCase() : ''
  const q = locationListSearch.value.trim().toLowerCase()

  const rows = (layoutItems.value || [])
    .filter(item => isLayoutLocalItem(item))
    .map(item => {
      const stats = getLayoutLocationStats(item, targetProd)
      const sortedStockItems = [...stats.stockItems]
        .map(st => ({
          ...st,
          isSameProduct: Boolean(targetCode && String(st.maHang || '').trim().toUpperCase() === targetCode)
        }))
        .sort((a, b) => {
          if (a.isSameProduct !== b.isSameProduct) return a.isSameProduct ? -1 : 1
          return compareByDodAndHsd(a, b)
        })
      const dodSourceItems = stats.hasSameProduct
        ? sortedStockItems.filter(st => st.isSameProduct)
        : sortedStockItems
      const topDodRank = dodSourceItems.length > 0 ? getDodSortRank(dodSourceItems[0].dodLevel) : 99
      const topHsd = dodSourceItems.length > 0 && dodSourceItems[0].hanSuDung
        ? new Date(dodSourceItems[0].hanSuDung).getTime()
        : Number.MAX_SAFE_INTEGER
      return { item, stats, sortedStockItems, topDodRank, topHsd }
    })
    .filter(row => {
      if (locationListOnlySameProduct.value && !row.stats.hasSameProduct) return false
      if (!q) return true
      if (String(row.item.maLocal || '').toLowerCase().includes(q)) return true
      if (String(row.item.ghiChu || '').toLowerCase().includes(q)) return true
      return row.sortedStockItems.some(st =>
        String(st.maHang || '').toLowerCase().includes(q) ||
        String(st.tenSanPham || '').toLowerCase().includes(q)
      )
    })

  rows.sort((a, b) => {
    if (locationListSortMode.value === 'smart') {
      if (a.stats.hasSameProduct !== b.stats.hasSameProduct) {
        return a.stats.hasSameProduct ? -1 : 1
      }
      if (a.topDodRank !== b.topDodRank) return a.topDodRank - b.topDodRank
      if (a.topHsd !== b.topHsd) return a.topHsd - b.topHsd
    }
    return String(a.item.maLocal || '').localeCompare(String(b.item.maLocal || ''), undefined, { numeric: true, sensitivity: 'base' })
  })

  return rows
})

const selectLayoutViTriPreview = (item) => {
  if (item.elementType !== 'line' && !item.maLocal.startsWith('LINE_') && item.elementType !== 'text') {
    selectedLayoutViTri.value = item.maLocal
  }
}

const confirmNhapKhoLayoutSelection = async () => {
  if (!selectedLayoutViTri.value) {
    alert('Vui lòng chọn vị trí')
    return
  }
  applySelectedLocation(selectedLayoutViTri.value)
}

const onNhapKhoLayoutElementDblClick = async (item) => {
  if (item.elementType !== 'line' && !item.maLocal.startsWith('LINE_') && item.elementType !== 'text') {
    selectedLayoutViTri.value = item.maLocal
    confirmNhapKhoLayoutSelection()
  }
}

const addNhapKhoDraftTicketFromMain = async () => {
  if (!selectedProductIdForNhapKho.value) {
    alert('Chưa chọn sản phẩm')
    return
  }
  
  if (!selectedNhapKhoViTri.value) {
    alert('Vui lòng chọn một mã vị trí có sẵn từ danh sách thả xuống hoặc sơ đồ kho.')
    return
  }
  
  const viTri = selectedNhapKhoViTri.value
  const soLuong = Math.trunc(Number(nhapKhoQuantity.value) || 0)

  if (soLuong <= 0) {
    alert('Vui lòng nhập số lượng lớn hơn 0')
    return
  }

  const productInfo = selectedProductForNhapKho.value
  const isThanhPham = productInfo?.loaiSanPham === 'Thành phẩm'

  if (isThanhPham && (!nhapKhoNgaySanXuat.value || !nhapKhoHanSuDung.value)) {
    alert('Vui lòng chọn Ngày sản xuất và Hạn sử dụng')
    return
  }
  
  const nsx = isThanhPham ? nhapKhoNgaySanXuat.value : null
  const hsd = isThanhPham ? nhapKhoHanSuDung.value : null
  const maHangStr = productInfo?.maSanPham || selectedProductIdForNhapKho.value
  const donViTinh = getDonViTinhForProduct(productInfo, currentLoaiNhapKho.value)
  const dinhLuong = productInfo?.dinhLuong || 0
  
  const draftKey = currentNhapKhoDraftKey.value
  if (!draftNhapKhoTickets.value[draftKey]) {
    draftNhapKhoTickets.value[draftKey] = []
  }
  
  const docTickets = draftNhapKhoTickets.value[draftKey]
  const existingIndex = docTickets.findIndex(d => 
    d.maHang === maHangStr && 
    d.viTri === viTri &&
    d.ngaySanXuat === nsx &&
    d.hanSuDung === hsd
  )
  
  if (existingIndex > -1) {
    const updatedTotal = (docTickets[existingIndex].soLuong || 0) + soLuong
    const split = splitQuantityByDinhLuong(updatedTotal, dinhLuong)
    docTickets[existingIndex].soLuong = updatedTotal
    docTickets[existingIndex].donViTinh = donViTinh
    docTickets[existingIndex].nhapChan = split.chan
    docTickets[existingIndex].nhapLe = split.le
    if (currentLoaiNhapKho.value === 'Nhập hàng trả về') {
      docTickets[existingIndex].lyDoTraVe = selectedTraVeLyDo.value
      docTickets[existingIndex].maKhachHang = selectedTraVeKhachHang.value
    }
  } else {
    const split = splitQuantityByDinhLuong(soLuong, dinhLuong)
    docTickets.push({
      id: Date.now().toString(),
      docNumber: selectedNhapKhoDoc.value,
      maHang: maHangStr,
      tenSanPham: productInfo?.tenSanPham || '',
      viTri: viTri,
      soLuong: soLuong,
      donViTinh: donViTinh,
      nhapChan: split.chan,
      nhapLe: split.le,
      ngaySanXuat: nsx,
      hanSuDung: hsd,
      loaiNhapXuat: currentLoaiNhapKho.value,
      lyDoTraVe: currentLoaiNhapKho.value === 'Nhập hàng trả về' ? selectedTraVeLyDo.value : null,
      maKhachHang: currentLoaiNhapKho.value === 'Nhập hàng trả về' ? selectedTraVeKhachHang.value : null
    })
  }
  
  nhapKhoQuantity.value = 0
}


const initXuatKhoDocModal = async (doc, groupType) => {
  currentLoaiNhapXuat.value = groupType || 'Thành phẩm'
  selectedXuatKhoType.value = getDocTypeLabel(selectedXuatKhoXe.value, doc) || 'Shipment'
  selectedXuatKhoDoc.value = doc
  xuatKhoActiveTab.value = 'xuatKho'
  showXuatKhoSTOModal.value = true
  await fetchProducts()
  xuatKhoSearchQuery.value = ''
  selectedProductIdForXuatKho.value = ''
  tonKhoList.value = []
  
  try {
    const mnv = nhanvienInfo.value?.mnv
    if (doc && mnv) {
      const res = await $fetch(`${apiBase}/XuatKhoTams?soChungTu=${doc}&maNhanVien=${mnv}`)
      draftLoadTickets.value[doc] = (res || []).map(mapXuatKhoTamItem)
    }
  } catch (err) {
    console.error(err)
  }
}

const openXuatKhoShipmentModal = async (shipment, groupType) => {
  if (groupType && groupType.toLowerCase().includes('nhập')) {
    selectedNhapKhoXe.value = selectedXuatKhoXe.value
    await openNhapKhoSTOModal(shipment, groupType, true)
    return
  }
  isNhapVoFlow.value = false
  await initXuatKhoDocModal(shipment, groupType)
}

const filteredXuatKhoProducts = computed(() => {
  let list = productsList.value
  if (currentLoaiNhapXuat.value && currentLoaiNhapXuat.value.toLowerCase().includes('vỏ')) {
    list = list.filter(p => p.loaiSanPham === 'Vỏ')
  } else {
    list = list.filter(p => p.loaiSanPham === 'Thành phẩm')
  }

  if (!xuatKhoSearchQuery.value) return list.slice(0, 50)
  const query = String(xuatKhoSearchQuery.value).trim().toLowerCase()
  
  const queryTokens = query.split(/\s+/)
  const isNumeric = /^\d+$/.test(query.replace(/\s+/g, ''))
  
  return list.filter(s => {
    if (isNumeric) {
      const ma = String(s.maSanPham || '').toLowerCase()
      return queryTokens.every(token => ma.includes(token))
    } else {
      const ten = String(s.tenSanPham || '').toLowerCase()
      return queryTokens.every(token => ten.includes(token))
    }
  }).slice(0, 50)
})

const selectXuatKhoProduct = async (sp) => {
  xuatKhoSearchQuery.value = sp.maSanPham
  selectedProductIdForXuatKho.value = sp.maSanPham
  showXuatKhoProductDropdown.value = false
  fetchTonKhoLocations()
}

const handleXuatKhoProductBlur = async () => {
  showXuatKhoProductDropdown.value = false
}

const onXuatKhoProductInput = async (e) => {
  xuatKhoSearchQuery.value = e.target.value
  selectedProductIdForXuatKho.value = '' 
  tonKhoList.value = []
  showXuatKhoProductDropdown.value = true
  selectedXuatKhoProductIndex.value = -1
}

const onXuatKhoArrowDown = async () => {
  if (!showXuatKhoProductDropdown.value) {
    showXuatKhoProductDropdown.value = true
    return
  }
  if (selectedXuatKhoProductIndex.value < filteredXuatKhoProducts.value.length - 1) {
    selectedXuatKhoProductIndex.value++
    scrollXuatKhoItem()
  }
}

const onXuatKhoArrowUp = async () => {
  if (selectedXuatKhoProductIndex.value > 0) {
    selectedXuatKhoProductIndex.value--
    scrollXuatKhoItem()
  }
}

const onXuatKhoEnter = async (e) => {
  e.preventDefault()
  if (showXuatKhoProductDropdown.value && selectedXuatKhoProductIndex.value >= 0 && selectedXuatKhoProductIndex.value < filteredXuatKhoProducts.value.length) {
    selectXuatKhoProduct(filteredXuatKhoProducts.value[selectedXuatKhoProductIndex.value])
  } else {
    showXuatKhoProductDropdown.value = false
  }
}

const scrollXuatKhoItem = async () => {
  setTimeout(() => {
    if (xuatKhoDropdownList.value) {
      const activeItem = xuatKhoDropdownList.value.querySelector('.bg-blue-100')
      if (activeItem) {
        activeItem.scrollIntoView({ block: 'nearest', behavior: 'smooth' })
      }
    }
  }, 50)
}

const fetchProducts = async () => {
  if (productsList.value.length > 0 || !khohangInfo.value?.id) return
  try {
    const res = await $fetch(`${apiBase}/Sanphams/ByKhohang/${khohangInfo.value.id}`)
    productsList.value = res || []
  } catch (err) {
    console.error(err)
  }
}

const fetchTonKhoLocations = async () => {
  if (!selectedProductIdForXuatKho.value) {
    tonKhoList.value = []
    return
  }
  loadingTonKho.value = true
  try {
    const productInfo = selectedProductForXuatKho.value
    const res = await $fetch(`${apiBase}/TonKhoHienTais/BySanPham/${selectedProductIdForXuatKho.value}`)
    tonKhoList.value = (res || []).map(t => {
      const dinhLuong = (t.dinhLuong && t.dinhLuong > 0) ? t.dinhLuong : (productInfo?.dinhLuong || 0)
      const tongKhaDung = computeTotalQuantity(t.tong, t.soLuongPalletChan, t.soThungLe, dinhLuong)
      const split = splitQuantityByDinhLuong(tongKhaDung, dinhLuong)
      return {
        ...t,
        dinhLuong,
        tongKhaDung,
        soLuongPalletChan: split.chan,
        soThungLe: split.le,
        xuatSoLuong: 0,
        isSubmitting: false
      }
    })
  } catch (err) {
    console.error(err)
    alert('Có lỗi tải tồn kho')
  } finally {
    loadingTonKho.value = false
  }
}

const addDraftTicket = async () => {
  const itemsToAdd = tonKhoList.value.filter(tk => (Math.trunc(Number(tk.xuatSoLuong) || 0)) > 0)
  if (itemsToAdd.length === 0) {
    alert('Vui lòng nhập số lượng xuất cho ít nhất 1 vị trí!')
    return
  }
  
  const productInfo = selectedProductForXuatKho.value
  const doc = selectedXuatKhoDoc.value
  const mnv = nhanvienInfo.value?.mnv
  const donViTinh = getDonViTinhForProduct(productInfo, currentLoaiNhapXuat.value)
  
  if (!mnv) {
    alert('Không tìm thấy thông tin nhân viên!')
    return
  }

  for (const tk of itemsToAdd) {
    const qty = Math.trunc(Number(tk.xuatSoLuong) || 0)
    if (qty > tk.tongKhaDung) {
      alert(`Vị trí ${tk.viTri}: Số lượng xuất (${qty} ${donViTinh}) vượt quá tồn kho khả dụng (${tk.tongKhaDung} ${donViTinh})!`)
      return
    }
  }

  try {
    for (const tk of itemsToAdd) {
      const qty = Math.trunc(Number(tk.xuatSoLuong) || 0)
      const dinhLuong = tk.dinhLuong || productInfo?.dinhLuong || 0
      const split = splitQuantityByDinhLuong(qty, dinhLuong)
      await $fetch(`${apiBase}/XuatKhoTams`, {
        method: 'POST',
        body: {
          maNhanVien: mnv,
          soChungTu: doc,
          maSanPham: tk.maHang,
          tenSanPham: productInfo?.tenSanPham || tk.tenSanPham,
          viTri: tk.viTri,
          soLuong: qty,
          donViTinh: donViTinh,
          soLuongChan: split.chan,
          soLuongLe: split.le,
          ngaySanXuat: tk.ngaySanXuat,
          hanSuDung: tk.hanSuDung,
          khohangId: khohangInfo.value?.id
        }
      })
      tk.xuatSoLuong = 0
    }

    // Refresh draft ticket list from server
    const res = await $fetch(`${apiBase}/XuatKhoTams?soChungTu=${doc}&maNhanVien=${mnv}`)
    draftLoadTickets.value[doc] = (res || []).map(mapXuatKhoTamItem)

    // Reload available locations
    await fetchTonKhoLocations()
  } catch (err) {
    console.error(err)
    alert(err.response?._data?.message || 'Có lỗi xảy ra khi giữ chỗ tồn kho.')
  }
}

const removeDraftItem = async (doc, itemId) => {
  try {
    await $fetch(`${apiBase}/XuatKhoTams/${itemId}`, {
      method: 'DELETE'
    })
    
    // Refresh draft ticket list from server
    const mnv = nhanvienInfo.value?.mnv
    if (doc && mnv) {
      const res = await $fetch(`${apiBase}/XuatKhoTams?soChungTu=${doc}&maNhanVien=${mnv}`)
      draftLoadTickets.value[doc] = (res || []).map(mapXuatKhoTamItem)
    }

    // Reload available locations
    await fetchTonKhoLocations()
  } catch (err) {
    console.error(err)
    alert('Có lỗi khi xóa mặt hàng tạm tính.')
  }
}

const rejectXuatKho = async () => {
  const reason = await prompt('Vui lòng nhập lý do hủy yêu cầu xuất kho (bắt buộc):')
  if (!reason || reason.trim() === '') return
  if (!await confirm(`Xác nhận hủy yêu cầu xuất kho với lý do: "${reason}" và cho xe ra cổng luôn?`)) return
  try {
    // Clear temporary picks
    const docs = selectedXuatKhoXe.value?.shipments || selectedXuatKhoXe.value?.stOs || selectedXuatKhoXe.value?.stos || []
    for (const doc of docs) {
      await $fetch(`${apiBase}/XuatKhoTams/Clear?soChungTu=${doc}&maNhanVien=${nhanvienInfo.value?.mnv}`, {
        method: 'POST'
      })
      draftLoadTickets.value[doc] = []
    }

    await $fetch(`${apiBase}/Danhsachxetrongkho/reject-xuatkho/${selectedXuatKhoXe.value.id}`, {
      method: 'POST',
      body: { lyDoHuy: reason }
    })
    showXuatKhoModal.value = false
    fetchData()
  } catch (err) {
    alert(err.response?._data?.message || 'Có lỗi xảy ra')
  }
}

const submitFinalXuatKho = async () => {
  const docs = Object.keys(draftLoadTickets.value)
  const payload = []
  const docTypeMap = {}
  const groupedChungTus = groupChungTus(selectedXuatKhoXe.value?.chungTus)
  Object.entries(groupedChungTus).forEach(([type, list]) => {
    list.forEach(d => {
      if (type.toLowerCase().includes('xuất')) {
        docTypeMap[d] = type
      }
    })
  })
  
  docs.forEach(doc => {
    const isSTO = selectedXuatKhoXe.value?.stOs?.includes(doc) || selectedXuatKhoXe.value?.stos?.includes(doc) || selectedXuatKhoXe.value?.sTOs?.includes(doc)
    const isShipment = selectedXuatKhoXe.value?.shipments?.includes(doc)
    const mappedType = docTypeMap[doc] || currentLoaiNhapXuat.value || ''
    const isXuatTrungChuyen = mappedType === 'Xuất trung chuyển' || (isSTO && mappedType !== 'Xuất khách hàng')
    const resolvedLoaiXuat = isXuatTrungChuyen ? 'Xuất trung chuyển' : 'Xuất khách hàng'
    
    draftLoadTickets.value[doc].forEach(tk => {
      payload.push({
        maSanPham: tk.maHang,
        tenSanPham: tk.tenSanPham,
        viTri: tk.viTri,
        ngaySanXuat: tk.ngaySanXuat,
        hanSuDung: tk.hanSuDung,
        soLuong: tk.xuatSoLuong || 0,
        donViTinh: tk.donViTinh,
        soLuongChan: tk.xuatChan || 0,
        soLuongLe: tk.xuatLe || 0,
        user: nhanvienInfo.value?.mnv || '',
        tenNhanVien: nhanvienInfo.value?.tnv || '',
        soSTO: isXuatTrungChuyen ? doc : (isSTO ? doc : null),
        soShipment: !isXuatTrungChuyen ? doc : (isShipment ? doc : null),
        sothe: selectedXuatKhoXe.value?.sothe,
        khohangId: khohangInfo.value?.id,
        loaiNhapXuat: resolvedLoaiXuat
      })
    })
  })
  
  if (payload.length === 0) {
    alert('Phiếu load trống, vui lòng chọn ít nhất 1 sản phẩm!')
    return
  }
  
  if (!await confirm(`Xác nhận ghi nhận xuất kho cho ${payload.length} mặt hàng?`)) return
  
  try {
    loading.value = true
    for (const item of payload) {
      await $fetch(`${apiBase}/PhatSinhSanPhams/XuatKho`, {
        method: 'POST',
        body: item
      })
    }
    
    // Dọn dẹp các bản ghi tạm giữ
    for (const doc of docs) {
      await $fetch(`${apiBase}/XuatKhoTams/Clear?soChungTu=${doc}&maNhanVien=${nhanvienInfo.value?.mnv}`, {
        method: 'POST'
      })
    }

    // Đánh dấu là đã hoàn tất xuất kho cho xe
    await $fetch(`${apiBase}/Danhsachxetrongkho/update-xuatkho/${selectedXuatKhoXe.value.id}`, {
      method: 'POST'
    })
    
    alert('Đã hoàn tất lập phiếu cẩu hàng xuất!')
    draftLoadTickets.value = {}
    showXuatKhoModal.value = false
    activeXuatHangTab.value = 1
    fetchData(false)
  } catch (err) {
    console.error(err)
    alert(err.response?._data?.message || 'Có lỗi khi xuất kho')
  } finally {
    loading.value = false
  }
}


// --- NHAP KHO / NHAP VO / NHAP TRA VE SCRIPT ---
const showNhapKhoModal = ref(false)
const selectedNhapKhoXe = ref(null)
const nhapKhoModalMode = ref('nhap') // 'nhap' | 'vo' | 'trave'
const traVeMetaByKey = ref({})

const nhapKhoModalMeta = computed(() => {
  if (nhapKhoModalMode.value === 'vo') {
    return {
      modalTitle: 'Chi tiết xe nhập vỏ',
      docHint: 'Nhấn để chọn nhập vỏ',
      submitLabel: 'Hoàn tất Nhập vỏ',
      expectedLoai: 'Nhập vỏ',
      confirmLabel: 'nhập vỏ',
      successLabel: 'Đã hoàn tất lập phiếu cẩu vỏ!'
    }
  }
  if (nhapKhoModalMode.value === 'trave') {
    return {
      modalTitle: 'Chi tiết xe nhập hàng trả về',
      docHint: 'Nhấn để chọn nhập hàng trả về',
      submitLabel: 'Hoàn tất Nhập hàng trả về',
      expectedLoai: 'Nhập hàng trả về',
      confirmLabel: 'nhập hàng trả về',
      successLabel: 'Đã hoàn tất lập phiếu cẩu hàng trả về!'
    }
  }
  return {
    modalTitle: 'Chi tiết xe nhập hàng',
    docHint: 'Nhấn để chọn nhập hàng',
    submitLabel: 'Hoàn tất Nhập hàng',
    expectedLoai: 'Nhập hàng',
    confirmLabel: 'nhập hàng',
    successLabel: 'Đã hoàn tất lập phiếu cẩu hàng nhập!'
  }
})

const showNhapKhoSTOModal = ref(false)
const nhapKhoActiveTab = ref('nhapKho')
const selectedNhapKhoType = ref('STO')
const selectedNhapKhoDoc = ref('')
const draftNhapKhoTickets = ref({})
const currentNhapKhoDraftKey = computed(() => getNhapKhoDraftKey(selectedNhapKhoXe.value?.id, currentLoaiNhapKho.value, selectedNhapKhoDoc.value))

watch([selectedTraVeLyDo, selectedTraVeKhachHang], ([lyDo, maKh]) => {
  if (currentLoaiNhapKho.value === 'Nhập hàng trả về' && currentNhapKhoDraftKey.value) {
    traVeMetaByKey.value[currentNhapKhoDraftKey.value] = { lyDoTraVe: lyDo || '', maKhachHang: maKh || '' }
  }
})

const nhapKhoSearchQuery = ref('')
const selectedProductIdForNhapKho = ref('')
const showNhapKhoProductDropdown = ref(false)
const selectedNhapKhoProductIndex = ref(-1)
const nhapKhoDropdownList = ref(null)

const openNhapKhoSTOModal = async (sto, groupType, isFromXuatKho = false) => {
  isNhapVoFlow.value = isFromXuatKho
  currentLoaiNhapKho.value = groupType || 'Thành phẩm'
  selectedNhapKhoType.value = getDocTypeLabel(selectedNhapKhoXe.value, sto) || 'STO'
  selectedNhapKhoDoc.value = sto

  if (groupType === 'Nhập hàng trả về') {
    const key = getNhapKhoDraftKey(selectedNhapKhoXe.value?.id, groupType, sto)
    const savedMeta = traVeMetaByKey.value[key]
    const details = selectedNhapKhoXe.value?.traVeDetails?.find(x => x.soShipment === sto)
    selectedTraVeLyDo.value = savedMeta?.lyDoTraVe ?? details?.lyDoTraVe ?? ''
    selectedTraVeKhachHang.value = savedMeta?.maKhachHang ?? details?.maKhachHang ?? ''
    traVeMetaByKey.value[key] = { lyDoTraVe: selectedTraVeLyDo.value, maKhachHang: selectedTraVeKhachHang.value }
  } else {
    selectedTraVeLyDo.value = ''
    selectedTraVeKhachHang.value = ''
  }

  showNhapKhoSTOModal.value = true
  fetchProducts()
  if (layoutItems.value.length === 0) fetchLayout()
  nhapKhoSearchQuery.value = ''
  selectedProductIdForNhapKho.value = ''
  tonKhoList.value = []
  nhapKhoViTriSearchQuery.value = ''
  nhapKhoQuantity.value = 0
}

const openNhapKhoShipmentModal = async (shipment) => {
  selectedNhapKhoType.value = 'Shipment'
  selectedNhapKhoDoc.value = shipment
  showNhapKhoSTOModal.value = true
  fetchProducts()
  if (layoutItems.value.length === 0) fetchLayout()
  nhapKhoSearchQuery.value = ''
  selectedProductIdForNhapKho.value = ''
  tonKhoList.value = []
  nhapKhoViTriSearchQuery.value = ''
  nhapKhoQuantity.value = 0
}

const filteredNhapKhoProducts = computed(() => {
  let list = productsList.value
  if (currentLoaiNhapKho.value && currentLoaiNhapKho.value.toLowerCase().includes('vỏ')) {
    list = list.filter(p => p.loaiSanPham === 'Vỏ')
  } else {
    list = list.filter(p => p.loaiSanPham === 'Thành phẩm')
  }

  if (!nhapKhoSearchQuery.value) return list.slice(0, 50)
  const query = String(nhapKhoSearchQuery.value).trim().toLowerCase()
  
  const queryTokens = query.split(/\s+/)
  const isNumeric = /^\d+$/.test(query.replace(/\s+/g, ''))
  
  return list.filter(s => {
    if (isNumeric) {
      const ma = String(s.maSanPham || '').toLowerCase()
      return queryTokens.every(token => ma.includes(token))
    } else {
      const ten = String(s.tenSanPham || '').toLowerCase()
      return queryTokens.every(token => ten.includes(token))
    }
  }).slice(0, 50)
})

const selectedProductForNhapKho = computed(() => {
  return productsList.value.find(p => p.maSanPham === selectedProductIdForNhapKho.value)
})

const nhapKhoCurrentDonViTinh = computed(() => {
  return getDonViTinhForProduct(selectedProductForNhapKho.value, currentLoaiNhapKho.value)
})

const nhapKhoPreviewSplit = computed(() => {
  return splitQuantityByDinhLuong(nhapKhoQuantity.value, selectedProductForNhapKho.value?.dinhLuong)
})

watch([nhapKhoNgaySanXuat, selectedProductForNhapKho], ([newNsx, sp]) => {
  if (newNsx && sp?.shelfLife > 0) {
    nhapKhoHanSuDung.value = addDaysToDate(newNsx, sp.shelfLife)
  }
})

const submitNhapVoSingleDoc = async () => {
  const doc = selectedNhapKhoDoc.value
  const draftKey = currentNhapKhoDraftKey.value
  const payload = []
  
  const isSTO = selectedNhapKhoXe.value?.stOs?.includes(doc) || selectedNhapKhoXe.value?.stos?.includes(doc)
  const isShipment = selectedNhapKhoXe.value?.shipments?.includes(doc)
  
  const tickets = draftNhapKhoTickets.value[draftKey] || []
  if (tickets.length === 0) {
    alert(currentLoaiNhapKho.value === 'Nhập hàng trả về' ? 'Vui lòng thêm ít nhất 1 mặt hàng trả về vào danh sách!' : 'Vui lòng thêm ít nhất 1 mã vỏ vào danh sách!')
    return
  }
  
  tickets.forEach(tk => {
    payload.push({
      maSanPham: tk.maHang,
      tenSanPham: tk.tenSanPham,
      viTri: tk.viTri,
      hanSuDung: tk.hanSuDung,
      ngaySanXuat: tk.ngaySanXuat,
      soLuong: tk.soLuong || 0,
      donViTinh: tk.donViTinh,
      soLuongChan: tk.nhapChan || 0,
      soLuongLe: tk.nhapLe || 0,
      user: nhanvienInfo.value?.mnv || '',
      tenNhanVien: nhanvienInfo.value?.tnv || '',
      soSTO: isSTO ? doc : null,
      soShipment: isShipment ? doc : null,
      sothe: selectedNhapKhoXe.value?.sothe,
      khohangId: khohangInfo.value?.id,
      loaiNhapXuat: currentLoaiNhapKho.value,
      lyDoTraVe: currentLoaiNhapKho.value === 'Nhập hàng trả về' ? selectedTraVeLyDo.value : null
    })
  })
  
  if (!await confirm(`Xác nhận ghi nhận ${currentLoaiNhapKho.value} cho chứng từ ${doc}?`)) return
  
  if (currentLoaiNhapKho.value === 'Nhập hàng trả về') {
    if (!selectedTraVeLyDo.value) {
      alert('Vui lòng chọn Loại trả về!')
      return
    }
    if ((selectedTraVeLyDo.value === 'Hàng đổi 1-1' || selectedTraVeLyDo.value === 'Thu hàng Lỗi') && !selectedTraVeKhachHang.value) {
      alert('Vui lòng nhập Code khách hàng!')
      return
    }
    try {
      await $fetch(`${apiBase}/Danhsachxetrongkho/update-trave-details`, {
        method: 'POST',
        body: {
          sothe: selectedNhapKhoXe.value?.sothe,
          soShipment: doc,
          lyDoTraVe: selectedTraVeLyDo.value,
          maKhachHang: selectedTraVeKhachHang.value
        }
      })
    } catch (e) {
      alert('Lỗi cập nhật thông tin trả về: ' + e.message)
      return
    }
  }

  try {
    loading.value = true
    for (const item of payload) {
      await $fetch(`${apiBase}/PhatSinhSanPhams/NhapKho`, {
        method: 'POST',
        body: item
      })
    }
    
    alert(currentLoaiNhapKho.value === 'Nhập hàng trả về' ? 'Đã hoàn tất lập phiếu cẩu hàng trả về!' : 'Đã hoàn tất lập phiếu cẩu vỏ!')
    delete draftNhapKhoTickets.value[draftKey]
    delete traVeMetaByKey.value[draftKey]
    showNhapKhoSTOModal.value = false
    await fetchData(false)
    const remainingKeys = Object.keys(draftNhapKhoTickets.value).filter(k =>
      k.startsWith(`${selectedNhapKhoXe.value?.id || ''}::${currentLoaiNhapKho.value}::`) && (draftNhapKhoTickets.value[k]?.length || 0) > 0
    )
    if (remainingKeys.length === 0) {
      showNhapKhoModal.value = false
      if (currentLoaiNhapKho.value === 'Nhập vỏ') activeNhapVoTab.value = 1
      else if (currentLoaiNhapKho.value === 'Nhập hàng trả về') activeNhapTraVeTab.value = 1
    } else if (selectedNhapKhoXe.value) {
      const updated = vehicles.value.find(v => v.id === selectedNhapKhoXe.value.id)
      if (updated) selectedNhapKhoXe.value = updated
    }
  } catch (err) {
    console.error(err)
    alert(err.response?._data?.message || `Có lỗi khi ${currentLoaiNhapKho.value}`)
  } finally {
    loading.value = false
  }
}

const selectNhapKhoProduct = async (sp) => {
  nhapKhoSearchQuery.value = sp.maSanPham
  selectedProductIdForNhapKho.value = sp.maSanPham
  showNhapKhoProductDropdown.value = false
  fetchTonKhoLocationsForNhapKho()
}

const handleNhapKhoProductBlur = async () => {
  showNhapKhoProductDropdown.value = false
}

const onNhapKhoProductInput = async (e) => {
  nhapKhoSearchQuery.value = e.target.value
  selectedProductIdForNhapKho.value = '' 
  tonKhoList.value = []
  showNhapKhoProductDropdown.value = true
  selectedNhapKhoProductIndex.value = -1
}

const onNhapKhoArrowDown = async () => {
  if (!showNhapKhoProductDropdown.value) {
    showNhapKhoProductDropdown.value = true
    return
  }
  if (selectedNhapKhoProductIndex.value < filteredNhapKhoProducts.value.length - 1) {
    selectedNhapKhoProductIndex.value++
    scrollNhapKhoItem()
  }
}

const onNhapKhoArrowUp = async () => {
  if (selectedNhapKhoProductIndex.value > 0) {
    selectedNhapKhoProductIndex.value--
    scrollNhapKhoItem()
  }
}

const onNhapKhoEnter = async (e) => {
  e.preventDefault()
  if (showNhapKhoProductDropdown.value && selectedNhapKhoProductIndex.value >= 0 && selectedNhapKhoProductIndex.value < filteredNhapKhoProducts.value.length) {
    selectNhapKhoProduct(filteredNhapKhoProducts.value[selectedNhapKhoProductIndex.value])
  } else {
    showNhapKhoProductDropdown.value = false
  }
}

const scrollNhapKhoItem = async () => {
  setTimeout(() => {
    if (nhapKhoDropdownList.value) {
      const activeItem = nhapKhoDropdownList.value.querySelector('.bg-blue-100')
      if (activeItem) {
        activeItem.scrollIntoView({ block: 'nearest', behavior: 'smooth' })
      }
    }
  }, 50)
}

const fetchTonKhoLocationsForNhapKho = async () => {
  if (!selectedProductIdForNhapKho.value) {
    tonKhoList.value = []
    return
  }
  loadingTonKho.value = true
  try {
    const res = await $fetch(`${apiBase}/TonKhoHienTais/BySanPham/${selectedProductIdForNhapKho.value}`)
    tonKhoList.value = (res || []).map(t => ({
      ...t,
      nhapChan: 0,
      nhapLe: 0,
      isSubmitting: false
    }))
  } catch (err) {
    console.error(err)
    alert('Có lỗi tải tồn kho')
  } finally {
    loadingTonKho.value = false
  }
}

const addNewLocationForNhapKho = async () => {
  if (!selectedProductIdForNhapKho.value) return
  tonKhoList.value.push({
    id: 'new_' + Date.now(),
    viTri: '',
    maHang: selectedProductIdForNhapKho.value,
    soLuongPalletChan: 0,
    soThungLe: 0,
    nhapChan: 0,
    nhapLe: 0,
    isNew: true
  })
}

const addNhapKhoDraftTicket = async () => {
  const itemsToAdd = tonKhoList.value.filter(tk => tk.nhapChan > 0 || tk.nhapLe > 0)
  if (itemsToAdd.length === 0) {
    alert('Vui lòng nhập số lượng nhập cho ít nhất 1 vị trí!')
    return
  }

  const missingLocation = itemsToAdd.find(tk => !tk.viTri || tk.viTri.trim() === '')
  if (missingLocation) {
    alert('Vui lòng nhập đầy đủ tên vị trí cho các hàng cần nhập!')
    return
  }
  
  const productInfo = productsList.value.find(p => p.maSanPham === selectedProductIdForNhapKho.value)
  const doc = selectedNhapKhoDoc.value
  const draftKey = currentNhapKhoDraftKey.value
  
  if (!draftNhapKhoTickets.value[draftKey]) {
    draftNhapKhoTickets.value[draftKey] = []
  }
  
  itemsToAdd.forEach(tk => {
    const existing = draftNhapKhoTickets.value[draftKey].find(d => d.maHang === tk.maHang && d.viTri === tk.viTri)
    if (existing) {
      existing.nhapChan = (existing.nhapChan || 0) + (tk.nhapChan || 0)
      existing.nhapLe = (existing.nhapLe || 0) + (tk.nhapLe || 0)
    } else {
      draftNhapKhoTickets.value[draftKey].push({
        id: Date.now() + Math.random(),
        docNumber: doc,
        loaiNhapXuat: currentLoaiNhapKho.value,
        maHang: tk.maHang,
        tenSanPham: productInfo?.tenSanPham || tk.tenSanPham,
        viTri: tk.viTri,
        hanSuDung: tk.hanSuDung,
        ngaySanXuat: tk.ngaySanXuat,
        nhapChan: tk.nhapChan || 0,
        nhapLe: tk.nhapLe || 0
      })
    }
    tk.nhapChan = 0
    tk.nhapLe = 0
  })
}

const removeNhapKhoDraftItem = async (doc, itemId) => {
  if (draftNhapKhoTickets.value[doc]) {
    draftNhapKhoTickets.value[doc] = draftNhapKhoTickets.value[doc].filter(i => i.id !== itemId)
  }
}
const rejectNhapKho = async () => {
  const reason = await prompt('Vui lòng nhập lý do hủy yêu cầu nhập kho (bắt buộc):')
  if (!reason || reason.trim() === '') return
  if (!await confirm(`Xác nhận hủy yêu cầu nhập kho với lý do: "${reason}" và cho xe ra cổng luôn?`)) return
  try {
    await $fetch(`${apiBase}/Danhsachxetrongkho/reject-nhapkho/${selectedNhapKhoXe.value.id}`, {
      method: 'POST',
      body: { lyDoHuy: reason }
    })
    showNhapKhoModal.value = false
    fetchData()
  } catch (err) {
    alert(err.response?._data?.message || 'Có lỗi xảy ra')
  }
}

const submitFinalNhapKho = async () => {
  const xe = selectedNhapKhoXe.value
  const mode = nhapKhoModalMode.value
  const meta = nhapKhoModalMeta.value
  if (!xe) return

  const draftKeys = Object.keys(draftNhapKhoTickets.value).filter(k => {
    if (mode === 'nhap') {
      return k.startsWith(`${xe.id}::Nhập hàng::`) || k.startsWith(`${xe.id}::Nhập trung chuyển::`)
    }
    return k.startsWith(`${xe.id}::${meta.expectedLoai}::`)
  })
  const payload = []
  const traVeUpdates = new Map()
  
  for (const draftKey of draftKeys) {
    const parts = draftKey.split('::')
    const keyType = parts[1] || meta.expectedLoai
    const keyDoc = parts.slice(2).join('::')
    const tickets = draftNhapKhoTickets.value[draftKey] || []
    if (tickets.length === 0) continue

    const metaTraVe = traVeMetaByKey.value[draftKey]
    if (mode === 'trave') {
      const lyDo = metaTraVe?.lyDoTraVe || tickets[0]?.lyDoTraVe || ''
      const maKh = metaTraVe?.maKhachHang || tickets[0]?.maKhachHang || ''
      if (!lyDo) {
        alert(`Vui lòng chọn Loại trả về cho chứng từ ${keyDoc}!`)
        return
      }
      if ((lyDo === 'Hàng đổi 1-1' || lyDo === 'Thu hàng Lỗi') && !maKh) {
        alert(`Vui lòng nhập Code khách hàng cho chứng từ ${keyDoc}!`)
        return
      }
      traVeUpdates.set(keyDoc, { lyDoTraVe: lyDo, maKhachHang: maKh })
    }

    tickets.forEach(tk => {
      const doc = tk.docNumber || keyDoc
      const rawLoai = tk.loaiNhapXuat || keyType || meta.expectedLoai
      const loai = mode === 'nhap' ? 'Nhập trung chuyển' : rawLoai
      const isSTO = xe?.stOs?.includes(doc) || xe?.stos?.includes(doc) || xe?.sTOs?.includes(doc)
      const isShipment = xe?.shipments?.includes(doc)
      const lyDoTraVe = mode === 'trave' ? (traVeUpdates.get(doc)?.lyDoTraVe || tk.lyDoTraVe || null) : null
      payload.push({
        maSanPham: tk.maHang,
        tenSanPham: tk.tenSanPham,
        viTri: tk.viTri,
        hanSuDung: tk.hanSuDung,
        ngaySanXuat: tk.ngaySanXuat,
        soLuong: tk.soLuong || 0,
        donViTinh: tk.donViTinh,
        soLuongChan: tk.nhapChan || 0,
        soLuongLe: tk.nhapLe || 0,
        user: nhanvienInfo.value?.mnv || '',
        tenNhanVien: nhanvienInfo.value?.tnv || '',
        soSTO: isSTO ? doc : null,
        soShipment: isShipment ? doc : null,
        sothe: xe?.sothe,
        khohangId: khohangInfo.value?.id,
        loaiNhapXuat: loai,
        lyDoTraVe: lyDoTraVe
      })
    })
  }
  
  if (payload.length === 0) {
    alert('Phiếu trống, vui lòng chọn ít nhất 1 sản phẩm!')
    return
  }
  
  if (!await confirm(`Xác nhận ghi nhận ${meta.confirmLabel} cho ${payload.length} mặt hàng?`)) return
  
  try {
    loading.value = true
    for (const [doc, info] of traVeUpdates.entries()) {
      await $fetch(`${apiBase}/Danhsachxetrongkho/update-trave-details`, {
        method: 'POST',
        body: {
          sothe: xe?.sothe,
          soShipment: doc,
          lyDoTraVe: info.lyDoTraVe,
          maKhachHang: info.maKhachHang
        }
      })
    }

    for (const item of payload) {
      await $fetch(`${apiBase}/PhatSinhSanPhams/NhapKho`, {
        method: 'POST',
        body: item
      })
    }
    
    // Chỉ đánh dấu hoàn tất nhập hàng chính khi đang ở menu Nhập hàng
    if (mode === 'nhap') {
      await $fetch(`${apiBase}/Danhsachxetrongkho/update-nhapkho/${xe.id}`, {
        method: 'POST'
      })
    }
    
    alert(meta.successLabel)
    draftKeys.forEach(k => {
      delete draftNhapKhoTickets.value[k]
      delete traVeMetaByKey.value[k]
    })
    showNhapKhoModal.value = false
    if (mode === 'nhap') activeNhapHangTab.value = 1
    else if (mode === 'vo') activeNhapVoTab.value = 1
    else if (mode === 'trave') activeNhapTraVeTab.value = 1
    fetchData(false)
  } catch (err) {
    console.error(err)
    alert(err.response?._data?.message || `Có lỗi khi ${meta.confirmLabel}`)
  } finally {
    loading.value = false
  }
}


const openAuditModal = async (xe) => {
  selectedAuditXe.value = xe
  showAuditModal.value = true
}

const closeAuditModal = async () => {
  showAuditModal.value = false
  selectedAuditXe.value = null
}

const handleAuditSuccess = async () => {
  closeAuditModal()
  fetchData(false)
}

const filteredVehicles = (tabIndex) => {
  const status = tabs[tabIndex].status
  return vehicles.value.filter(v => v.trangThai === status)
}

const now = ref(new Date())

const computeThoiGianTrongSan = (xe) => {
  if (!xe.xacNhanVaoCong_Time) return "00:00:00"
  
  // Backend is sending DateTime already in UTC+7 but marked as UTC (Z). 
  // Strip 'Z' so JS parses it as local time correctly.
  const startStr = xe.xacNhanVaoCong_Time.endsWith('Z') ? xe.xacNhanVaoCong_Time.slice(0, -1) : xe.xacNhanVaoCong_Time;
  const start = new Date(startStr)
  
  let end = now.value
  if (xe.xacNhanRaCong_Time) {
    const endStr = xe.xacNhanRaCong_Time.endsWith('Z') ? xe.xacNhanRaCong_Time.slice(0, -1) : xe.xacNhanRaCong_Time;
    end = new Date(endStr)
  }
  
  const diff = Math.max(0, end - start)
  const hours = Math.floor(diff / 3600000)
  const minutes = Math.floor((diff % 3600000) / 60000)
  const seconds = Math.floor((diff % 60000) / 1000)
  
  return `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`
}

const fetchData = async (showLoading = true) => {
  if (!khohangInfo.value?.id) return
  if (showLoading) loading.value = true
  try {
    const res = await $fetch(`${apiBase}/Danhsachxetrongkho/dashboard?khohangId=${khohangInfo.value.id}`)
    vehicles.value = res || []
  } catch (err) {
    console.error(err)
    if (showLoading) alert('Có lỗi khi tải danh sách xe')
  } finally {
    if (showLoading) loading.value = false
  }
}

const fetchLayout = async () => {
  if (!khohangInfo.value?.id) return
  loadingLayout.value = true
  try {
    const [res] = await Promise.all([
      $fetch(`${apiBase}/Layoutkhos?khohangId=${khohangInfo.value.id}`),
      fetchLayoutTonKho()
    ])
    layoutItems.value = res || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải layout kho')
  } finally {
    loadingLayout.value = false
  }
}

watch(activeMenu, (newMenu) => {
  if (newMenu === 'demkho' || newMenu === 'holdunhold') {
    fetchLayout()
  }
  // Nếu chuyển khỏi menu báo cáo thì reset report
  if (newMenu !== 'baocao') {
    activeReport.value = null
    baocaoTonKhoLoading.value = false
  }
})

// --- Hold / UnHold State & Logic ---
const holdProductFilter = ref('')
const holdStatusFilter = ref('all') // 'all' | 'hold' | 'normal'
const holdSortMode = ref('dod_vitri') // 'dod_vitri' | 'vitri'
const showHoldUnHoldModal = ref(false)
const selectedHoldItem = ref(null)
const holdModalSoLuong = ref(0)
const holdModalNote = ref('')
const holdModalSubmitting = ref(false)

const holdTotalCount = computed(() => {
  return (layoutTonKhoData.value || []).filter(tk => Boolean(tk.isHold)).length
})

const holdModalDinhLuong = computed(() => {
  if (!selectedHoldItem.value) return 0
  const prod = productsByCodeMap.value.get(String(selectedHoldItem.value.maHang || '').trim().toUpperCase())
  return (prod?.dinhLuong > 0) ? Number(prod.dinhLuong) : (Number(selectedHoldItem.value.dinhLuong) || 0)
})

const holdModalSplit = computed(() => {
  const qty = Math.max(0, Math.trunc(Number(holdModalSoLuong.value) || 0))
  return splitQuantityByDinhLuong(qty, holdModalDinhLuong.value)
})

const filteredHoldUnHoldRows = computed(() => {
  const q = holdProductFilter.value.trim().toLowerCase()
  const statusFilter = holdStatusFilter.value

  const layoutByKey = new Map()
  for (const item of layoutItems.value || []) {
    if (!isLayoutLocalItem(item)) continue
    const key = String(item.maLocal || '').trim().toUpperCase()
    if (key && !layoutByKey.has(key)) {
      layoutByKey.set(key, item)
    }
  }

  // Collect all unique locations that have stock (from layoutStockByViTri)
  const rows = []
  for (const [key, stockEntry] of layoutStockByViTri.value.entries()) {
    const layoutItem = layoutByKey.get(key) || null
    const maLocal = layoutItem?.maLocal || stockEntry.items[0]?.viTri || key
    const stats = layoutItem
      ? getLayoutLocationStats(layoutItem, null)
      : {
          capacity: null,
          used: stockEntry.usedPallets,
          remaining: null,
          hasSameProduct: false,
          blockStacking: 1,
          stockItems: stockEntry.items,
          isConfigured: false
        }

    const filteredItems = [...stockEntry.items]
      .filter(st => {
        if (statusFilter === 'hold' && !st.isHold) return false
        if (statusFilter === 'normal' && st.isHold) return false
        if (!q) return true
        return (
          String(st.maHang || '').toLowerCase().includes(q) ||
          String(st.tenSanPham || '').toLowerCase().includes(q) ||
          String(maLocal || '').toLowerCase().includes(q)
        )
      })
      .sort((a, b) => {
        const dodCmp = compareByDodAndHsd(a, b)
        if (dodCmp !== 0) return dodCmp
        if (a.isHold !== b.isHold) return a.isHold ? -1 : 1
        return String(a.maHang || '').localeCompare(String(b.maHang || ''), undefined, { numeric: true, sensitivity: 'base' })
      })

    if (filteredItems.length === 0) continue

    const topDodRank = getDodSortRank(filteredItems[0].dodLevel)
    const topHsd = filteredItems[0].hanSuDung
      ? new Date(filteredItems[0].hanSuDung).getTime()
      : Number.MAX_SAFE_INTEGER
    const hasHold = filteredItems.some(st => st.isHold)

    rows.push({
      key,
      maLocal,
      item: layoutItem,
      stats,
      sortedStockItems: filteredItems,
      topDodRank,
      topHsd,
      hasHold
    })
  }

  rows.sort((a, b) => {
    if (holdSortMode.value === 'dod_vitri') {
      if (a.topDodRank !== b.topDodRank) return a.topDodRank - b.topDodRank
      if (a.topHsd !== b.topHsd) return a.topHsd - b.topHsd
    }
    return String(a.maLocal || '').localeCompare(String(b.maLocal || ''), undefined, { numeric: true, sensitivity: 'base' })
  })

  return rows
})

const refreshHoldUnHoldData = async () => {
  await fetchLayout()
}

const exportHoldUnHoldExcel = async () => {
  if (filteredHoldUnHoldRows.value.length === 0) return
  try {
    const ExcelJSModule = await import('exceljs')
    const ExcelJS = ExcelJSModule.default || ExcelJSModule
    const wb = new ExcelJS.Workbook()
    const ws = wb.addWorksheet('Hold_UnHold')

    const headers = [
      'VỊ TRÍ',
      'DÃY',
      'STT',
      'SỨC CHỨA (PL)',
      'SỬ DỤNG (PL)',
      'CÒN LẠI (PL)',
      'TRẠNG THÁI',
      'MÃ SẢN PHẨM',
      'TÊN SẢN PHẨM',
      'SỐ CHẴN',
      'SỐ LẺ',
      'ĐỊNH LƯỢNG',
      'TỔNG',
      'NSX',
      'HSD',
      'TRẠNG THÁI D.O.D',
      'LÝ DO HOLD',
      'NGƯỜI HOLD'
    ]

    ws.columns = [
      { width: 14 }, // VỊ TRÍ
      { width: 10 }, // DÃY
      { width: 10 }, // STT
      { width: 14 }, // SỨC CHỨA
      { width: 14 }, // SỬ DỤNG
      { width: 14 }, // CÒN LẠI
      { width: 14 }, // TRẠNG THÁI
      { width: 14 }, // MÃ SP
      { width: 38 }, // TÊN SP
      { width: 11 }, // SỐ CHẴN
      { width: 11 }, // SỐ LẺ
      { width: 12 }, // ĐỊNH LƯỢNG
      { width: 12 }, // TỔNG
      { width: 14 }, // NSX
      { width: 14 }, // HSD
      { width: 24 }, // DOD
      { width: 24 }, // LÝ DO HOLD
      { width: 18 }  // NGƯỜI HOLD
    ]

    const thinBorder = {
      top: { style: 'thin', color: { argb: 'FFCBD5E1' } },
      left: { style: 'thin', color: { argb: 'FFCBD5E1' } },
      bottom: { style: 'thin', color: { argb: 'FFCBD5E1' } },
      right: { style: 'thin', color: { argb: 'FFCBD5E1' } }
    }

    const headerRow = ws.getRow(1)
    headerRow.height = 28
    headers.forEach((text, idx) => {
      const cell = headerRow.getCell(idx + 1)
      cell.value = text
      cell.font = { name: 'Calibri', size: 10, bold: true, color: { argb: 'FFFFFFFF' } }
      cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FF1E3A8A' } }
      cell.alignment = { vertical: 'middle', horizontal: 'center', wrapText: true }
      cell.border = thinBorder
    })

    let rowIdx = 2
    for (const row of filteredHoldUnHoldRows.value) {
      for (const st of row.sortedStockItems) {
        const excelRow = ws.getRow(rowIdx++)
        excelRow.height = 21

        const values = [
          row.maLocal || '',
          row.item?.hang || '',
          row.item?.cot || '',
          row.stats.isConfigured ? Number(row.stats.capacity) : null,
          Number(row.stats.used) || 0,
          row.stats.isConfigured ? Number(row.stats.remaining) : null,
          st.isHold ? 'HOLD' : 'Bình thường',
          st.maHang || '',
          st.tenSanPham || '',
          Number(st.chan) || 0,
          Number(st.le) || 0,
          Number(st.dinhLuong) || null,
          Number(st.tong) || 0,
          st.ngaySanXuat ? formatDate(st.ngaySanXuat) : '',
          st.hanSuDung ? formatDate(st.hanSuDung) : '',
          st.dodLabel || '',
          st.holdNote || '',
          st.holdBy || ''
        ]

        values.forEach((val, cIdx) => {
          const cell = excelRow.getCell(cIdx + 1)
          cell.value = val
          cell.border = thinBorder
          cell.font = {
            name: 'Calibri',
            size: 10,
            bold: cIdx === 0 || cIdx === 6 || cIdx === 7 || cIdx === 12,
            color: { argb: 'FF0F172A' }
          }

          if (cIdx === 6) {
            cell.alignment = { vertical: 'middle', horizontal: 'center' }
            if (st.isHold) {
              cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFDC2626' } }
              cell.font = { name: 'Calibri', size: 10, bold: true, color: { argb: 'FFFFFFFF' } }
            } else {
              cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFD1FAE5' } }
              cell.font = { name: 'Calibri', size: 10, bold: true, color: { argb: 'FF047857' } }
            }
          } else if (cIdx === 15 && st.dodBgColor) {
            const bgArgb = 'FF' + String(st.dodBgColor).replace('#', '').toUpperCase()
            const textArgb = st.dodTextColor ? ('FF' + String(st.dodTextColor).replace('#', '').toUpperCase()) : 'FF000000'
            cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: bgArgb } }
            cell.font = { name: 'Calibri', size: 10, bold: true, color: { argb: textArgb } }
            cell.alignment = { vertical: 'middle', horizontal: 'left', indent: 1 }
          } else if ([3, 4, 5, 9, 10, 11, 12].includes(cIdx)) {
            cell.alignment = { vertical: 'middle', horizontal: 'right' }
            cell.numFmt = '#,##0'
          } else if ([1, 2, 13, 14].includes(cIdx)) {
            cell.alignment = { vertical: 'middle', horizontal: 'center' }
          } else {
            cell.alignment = { vertical: 'middle', horizontal: 'left' }
          }
        })
      }
    }

    const buffer = await wb.xlsx.writeBuffer()
    const blob = new Blob([buffer], {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    })
    const url = URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = `DanhSach_Hold_UnHold_${new Date().toISOString().slice(0, 10)}.xlsx`
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    URL.revokeObjectURL(url)
  } catch (err) {
    console.error('Lỗi xuất Excel danh sách Hold/UnHold:', err)
    alert('Lỗi khi xuất file Excel danh sách Hold/UnHold')
  }
}

const openHoldUnHoldModal = (stockItem) => {
  if (!stockItem) return
  selectedHoldItem.value = { ...stockItem }
  holdModalSoLuong.value = Number(stockItem.tong) || 0
  holdModalNote.value = ''
  showHoldUnHoldModal.value = true
}

const onHoldLocationRowDblClick = (row) => {
  if (row?.sortedStockItems?.length > 0) {
    openHoldUnHoldModal(row.sortedStockItems[0])
  }
}

const closeHoldUnHoldModal = () => {
  showHoldUnHoldModal.value = false
  selectedHoldItem.value = null
  holdModalSoLuong.value = 0
  holdModalNote.value = ''
}

const submitHoldAction = async () => {
  if (!selectedHoldItem.value || holdModalSubmitting.value) return
  const qty = Math.trunc(Number(holdModalSoLuong.value) || 0)
  if (qty <= 0) {
    alert('Vui lòng nhập số lượng Hold lớn hơn 0.')
    return
  }
  holdModalSubmitting.value = true
  try {
    const res = await $fetch(`${apiBase}/TonKhoHienTais/Hold`, {
      method: 'POST',
      body: {
        tonKhoHienTaiId: selectedHoldItem.value.id,
        soLuong: qty,
        ghiChu: holdModalNote.value?.trim() || null,
        nguoiThucHien: nhanvienInfo.value?.tnv || nhanvienInfo.value?.manv || ''
      }
    })
    closeHoldUnHoldModal()
    await fetchLayoutTonKho()
    alert(res?.message || 'Hold thành công!')
  } catch (err) {
    console.error('Lỗi khi Hold sản phẩm:', err)
    alert(err?.data?.message || err?.message || 'Lỗi khi Hold sản phẩm')
  } finally {
    holdModalSubmitting.value = false
  }
}

const submitUnHoldAction = async () => {
  if (!selectedHoldItem.value || holdModalSubmitting.value) return
  const qty = Math.trunc(Number(holdModalSoLuong.value) || 0)
  if (qty <= 0) {
    alert('Vui lòng nhập số lượng UnHold lớn hơn 0.')
    return
  }
  holdModalSubmitting.value = true
  try {
    const res = await $fetch(`${apiBase}/TonKhoHienTais/UnHold`, {
      method: 'POST',
      body: {
        tonKhoHienTaiId: selectedHoldItem.value.id,
        soLuong: qty,
        nguoiThucHien: nhanvienInfo.value?.tnv || nhanvienInfo.value?.manv || ''
      }
    })
    closeHoldUnHoldModal()
    await fetchLayoutTonKho()
    alert(res?.message || 'UnHold thành công!')
  } catch (err) {
    console.error('Lỗi khi UnHold sản phẩm:', err)
    alert(err?.data?.message || err?.message || 'Lỗi khi UnHold sản phẩm')
  } finally {
    holdModalSubmitting.value = false
  }
}

const fetchDemKhoTam = async () => {
  if (!khohangInfo.value?.id) return
  try {
    const res = await $fetch(`${apiBase}/DemKho/Tam/${khohangInfo.value.id}`)
    currentCountSession.value = res || []
  } catch (err) {
    console.error(err)
  }
}

const startNewCountSession = async () => {
  if (!khohangInfo.value?.id) return
  if (!confirm('Bạn có chắc muốn Bắt đầu đếm kho mới? Toàn bộ dữ liệu Bảng tạm đếm kho (của bạn và người khác) hiện tại sẽ bị XÓA.')) return
  
  try {
    await $fetch(`${apiBase}/DemKho/Tam/Clear/${khohangInfo.value.id}`, {
      method: 'DELETE'
    })
    
    await fetchDemKhoTam()
    alert('Đã xóa dữ liệu bảng tạm. Bạn có thể bắt đầu phiên đếm mới.')
  } catch (err) {
    console.error(err)
    alert(err.data?.title || 'Có lỗi khi xóa bảng tạm')
  }
}

watch(activeDemKhoTab, (newVal) => {
  if (newVal === 'sodem') {
    fetchDemKhoTam()
  }
})

watch(khohangInfo, (newVal) => {
  if (newVal) {
    fetchDemKhoTam()
  }
})

const activeReport = ref(null)

const getLocalDateString = () => {
  const d = new Date()
  const offset = d.getTimezoneOffset() * 60000
  return new Date(d - offset).toISOString().split('T')[0]
}
const nhapxuatDate = ref(getLocalDateString())
const baocaoNhapXuatData = ref([])
const baocaoNhapXuatLoading = ref(false)

const fetchBaocaoNhapXuat = async () => {
  if (!khohangInfo.value?.id) return
  baocaoNhapXuatLoading.value = true
  try {
    if (productsList.value.length === 0) {
      await fetchProducts()
    }
    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/ByDateAndKhohang?khohangId=${khohangInfo.value.id}&date=${nhapxuatDate.value}`)
    baocaoNhapXuatData.value = res || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải báo cáo nhập xuất')
  } finally {
    baocaoNhapXuatLoading.value = false
  }
}

const openReport = async (reportType) => {
  activeReport.value = reportType
  if (reportType === 'tonkho') {
    fetchBaocaoTonKho()
  } else if (reportType === 'nhapxuat') {
    fetchBaocaoNhapXuat()
  } else if (reportType === 'demkho') {
    fetchBaocaoDemKho()
  } else if (reportType === 'dieuchuyen') {
    fetchBaocaoDieuChuyen()
  } else if (reportType === 'capnhatkho') {
    fetchBaocaoCapNhatKho()
  }
}

// ==== STATE BÁO CÁO CẬP NHẬT KHO ====
const capNhatKhoFromDate = ref(getLocalDateString())
const capNhatKhoToDate = ref(getLocalDateString())
const capNhatKhoStatusFilter = ref('all') // 'all' | 'error' | 'ok'
const activeBaocaoCapNhatKhoTab = ref('phieu') // 'phieu' | 'lichsu'
const baocaoCapNhatKhoLoading = ref(false)
const baocaoCapNhatKhoItems = ref([])
const baocaoCapNhatKhoHistories = ref([])
const baocaoCapNhatKhoSummary = ref({ totalCount: 0, verifiedCount: 0, errorOrMismatchCount: 0 })
const reupdatingPhatSinhId = ref(null)

const showCapNhatKhoHistoryModal = ref(false)
const selectedCapNhatKhoItem = ref(null)
const selectedCapNhatKhoHistories = ref([])
const loadingSelectedHistory = ref(false)

const filteredCapNhatKhoItems = computed(() => {
  if (capNhatKhoStatusFilter.value === 'error') {
    return baocaoCapNhatKhoItems.value.filter(i => i.canReupdate)
  }
  if (capNhatKhoStatusFilter.value === 'ok') {
    return baocaoCapNhatKhoItems.value.filter(i => !i.canReupdate)
  }
  return baocaoCapNhatKhoItems.value
})

const getUpdateStatusBadgeClass = (status) => {
  if (status === 'Updated') return 'bg-emerald-100 text-emerald-700'
  if (status === 'Pending' || status === 'Unchecked') return 'bg-amber-100 text-amber-800'
  return 'bg-red-100 text-red-700'
}

const getCheckStatusBadgeClass = (status) => {
  if (status === 'Matched') return 'bg-emerald-100 text-emerald-700'
  if (status === 'Unchecked') return 'bg-amber-100 text-amber-800'
  return 'bg-red-100 text-red-700'
}

const fetchBaocaoCapNhatKho = async () => {
  if (!khohangInfo.value?.id) return
  baocaoCapNhatKhoLoading.value = true
  try {
    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/UpdateReport`, {
      params: {
        khohangId: khohangInfo.value.id,
        fromDate: capNhatKhoFromDate.value,
        toDate: capNhatKhoToDate.value
      }
    })
    baocaoCapNhatKhoSummary.value = res?.summary || { totalCount: 0, verifiedCount: 0, errorOrMismatchCount: 0 }
    baocaoCapNhatKhoItems.value = res?.items || []
    baocaoCapNhatKhoHistories.value = res?.histories || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải báo cáo cập nhật kho')
  } finally {
    baocaoCapNhatKhoLoading.value = false
  }
}

const openCapNhatKhoHistory = async (item) => {
  selectedCapNhatKhoItem.value = item
  showCapNhatKhoHistoryModal.value = true
  loadingSelectedHistory.value = true
  selectedCapNhatKhoHistories.value = []
  try {
    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/History/${item.id}`)
    selectedCapNhatKhoHistories.value = res || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải lịch sử cập nhật tồn kho')
  } finally {
    loadingSelectedHistory.value = false
  }
}

const reupdatePhatSinh = async (item) => {
  if (!item?.id) return
  if (!await confirm(`Xác nhận chạy Reupdate tồn kho trên server cho phiếu #${item.id} (${item.maSanPham} - vị trí ${item.viTri})?`)) return
  reupdatingPhatSinhId.value = item.id
  try {
    const nguoi = nhanvienInfo.value?.tnv || nhanvienInfo.value?.mnv || 'Thủ kho'
    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/Reupdate/${item.id}`, {
      method: 'POST',
      params: { nguoiThucHien: nguoi }
    })
    alert(res?.message || 'Reupdate tồn kho thành công!')
    await fetchBaocaoCapNhatKho()
    if (showCapNhatKhoHistoryModal.value && selectedCapNhatKhoItem.value?.id === item.id) {
      const updatedItem = baocaoCapNhatKhoItems.value.find(x => x.id === item.id)
      if (updatedItem) selectedCapNhatKhoItem.value = updatedItem
      await openCapNhatKhoHistory(updatedItem || item)
    }
  } catch (err) {
    console.error(err)
    alert(err.response?._data?.message || err.data?.message || 'Có lỗi xảy ra khi Reupdate tồn kho')
    await fetchBaocaoCapNhatKho()
  } finally {
    reupdatingPhatSinhId.value = null
  }
}

const exportBaocaoCapNhatKhoExcel = () => {
  if (!filteredCapNhatKhoItems.value.length) return
  const rows = filteredCapNhatKhoItems.value.map(item => ({
    'ID Phiếu': item.id,
    'Thời gian': formatDate(item.thoiGian, true),
    'Loại phát sinh': item.loaiPhatSinh,
    'Phân loại': item.loaiNhapXuat || '',
    'Chứng từ': item.soChungTu || '',
    'Mã SP': item.maSanPham,
    'Tên sản phẩm': item.tenSanPham || '',
    'Vị trí': item.viTri,
    'Tồn trước update': item.tonKhoTruocUpdate ?? '',
    'SL thay đổi': item.soLuongThayDoi ?? 0,
    'ĐVT': item.donViTinh || '',
    'Tồn kỳ vọng': item.tonKhoKyVong ?? '',
    'Tồn sau update': item.tonKhoSauUpdate ?? '',
    'Lệch so với phiếu': item.lechSoVoiPhieu ?? 0,
    'Tồn hiện tại DB': item.tonKhoHienTaiThucTe ?? 0,
    'Tồn lý thuyết sổ cái': item.tonKhoLyThuyet ?? 0,
    'Status Update': item.statusUpdateTonKho,
    'Check Status': item.checkStatus,
    'Khớp 100%': item.isVerifiedExact ? 'Đúng' : 'Lỗi/Lệch',
    'Người thao tác': item.tenNhanVien || item.user || '',
    'Ghi chú hậu kiểm': item.updateTonKhoNote || ''
  }))
  const ws = XLSX.utils.json_to_sheet(rows)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'BaoCaoCapNhatKho')
  XLSX.writeFile(wb, `BaoCaoCapNhatKho_${capNhatKhoFromDate.value}_den_${capNhatKhoToDate.value}.xlsx`)
}

const closeReport = async () => {
  activeReport.value = null
}

const parseViTri = (viTri) => {
  if (!viTri) return { day: '', stt: '' }
  const match = viTri.match(/^([a-zA-ZÀ-ỹ\s]+)?(\d+)?$/)
  if (match) {
    return {
      day: match[1] || '',
      stt: match[2] || ''
    }
  }
  return { day: viTri, stt: '' }
}

const getRemainingShelfLifePercentage = (nsx, hsd) => {
  if (!nsx || !hsd) return ''
  const nsxDate = new Date(nsx)
  const hsdDate = new Date(hsd)
  const today = new Date()
  
  const totalDuration = hsdDate.getTime() - nsxDate.getTime()
  if (totalDuration <= 0) return '0%'
  
  const remainingDuration = hsdDate.getTime() - today.getTime()
  if (remainingDuration <= 0) return '0%'
  
  const percent = Math.round((remainingDuration / totalDuration) * 100)
  return `${percent}%`
}

const getProductShelfLife = (item) => {
  if (item?.shelfLife !== null && item?.shelfLife !== undefined && item?.shelfLife !== '') {
    return item.shelfLife
  }
  const sp = productsList.value.find(p => p.maSanPham === item?.maHang)
  return sp?.shelfLife !== null && sp?.shelfLife !== undefined ? sp.shelfLife : ''
}

const baocaoTonKhoData = ref([])
const baocaoTonKhoActiveTab = ref('Thành phẩm')

const baocaoTonKhoDateShort = computed(() => {
  const now = new Date()
  const dd = String(now.getDate()).padStart(2, '0')
  const mm = String(now.getMonth() + 1).padStart(2, '0')
  const yy = String(now.getFullYear()).slice(-2)
  return `${dd}/${mm}/${yy}`
})

const baocaoTonKhoDateEn = computed(() => {
  const now = new Date()
  const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
  const mmm = months[now.getMonth()]
  const dd = String(now.getDate()).padStart(2, '0')
  const yyyy = now.getFullYear()
  return `${mmm}/${dd}/${yyyy}`
})

const baocaoTonKhoVoSummary = computed(() => {
  if (baocaoTonKhoActiveTab.value !== 'Vỏ') return []
  const totalsMap = new Map()

  for (const sp of productsList.value) {
    if (sp.loaiSanPham === 'Vỏ' && sp.maSanPham) {
      const code = String(sp.maSanPham).trim()
      if (code && !totalsMap.has(code)) {
        totalsMap.set(code, 0)
      }
    }
  }

  for (const item of filteredBaocaoTonKhoData.value) {
    const code = String(item.maHang || '').trim()
    if (!code) continue
    totalsMap.set(code, (totalsMap.get(code) || 0) + (Number(item.tong) || 0))
  }

  return Array.from(totalsMap.entries()).map(([maHang, soLuong]) => ({
    maHang,
    soLuong
  }))
})

const totalThanhPhamChan = computed(() => {
  return baocaoTonKhoData.value
    .filter(item => {
      if (item.loaiHang) return item.loaiHang === 'Thành phẩm'
      const sp = productsList.value.find(p => p.maSanPham === item.maHang)
      return (sp?.loaiSanPham || 'Thành phẩm') === 'Thành phẩm'
    })
    .reduce((sum, item) => sum + (item.soLuongPalletChan || 0), 0)
})

const filteredBaocaoTonKhoData = computed(() => {
  if (baocaoTonKhoActiveTab.value === 'Vỏ') {
    const baseVo = baocaoTonKhoData.value.filter(item => {
      if (item.loaiHang) return item.loaiHang === 'Vỏ'
      const sp = productsList.value.find(p => p.maSanPham === item.maHang)
      return sp?.loaiSanPham === 'Vỏ'
    })
    
    const palletProduct = productsList.value.find(p => p.maSanPham === '0514')
    const palletName = palletProduct?.tenSanPham || 'Pallet Rental'
    const palletDinhLuong = palletProduct?.dinhLuong || 11
    
    const virtualRow = {
      id: 'virtual_pallet_tp',
      viTri: 'Pallet chứa TP',
      maHang: '0514',
      tenSanPham: palletName,
      ngaySanXuat: null,
      hanSuDung: null,
      soLuongPalletChan: null,
      soThungLe: totalThanhPhamChan.value,
      dinhLuong: palletDinhLuong,
      tong: totalThanhPhamChan.value,
      isVirtual: true
    }
    
    return [virtualRow, ...baseVo]
  } else if (baocaoTonKhoActiveTab.value === 'Thành phẩm') {
    return baocaoTonKhoData.value.filter(item => {
      if (item.loaiHang) return item.loaiHang === 'Thành phẩm'
      const sp = productsList.value.find(p => p.maSanPham === item.maHang)
      return (sp?.loaiSanPham || 'Thành phẩm') === 'Thành phẩm'
    })
  } else {
    return baocaoTonKhoData.value.filter(item => item.loaiHang === baocaoTonKhoActiveTab.value)
  }
})

const baocaoTonKhoThanhPhamCount = computed(() => {
  return baocaoTonKhoData.value.filter(item => {
    if (item.loaiHang) return item.loaiHang === 'Thành phẩm'
    const sp = productsList.value.find(p => p.maSanPham === item.maHang)
    return (sp?.loaiSanPham || 'Thành phẩm') === 'Thành phẩm'
  }).length
})

const baocaoTonKhoVoCount = computed(() => {
  const baseVoCount = baocaoTonKhoData.value.filter(item => {
    if (item.loaiHang) return item.loaiHang === 'Vỏ'
    const sp = productsList.value.find(p => p.maSanPham === item.maHang)
    return sp?.loaiSanPham === 'Vỏ'
  }).length
  return baseVoCount + 1
})

const baocaoTonKhoDoi11Count = computed(() => baocaoTonKhoData.value.filter(item => item.loaiHang === 'Hàng đổi 1-1').length)
const baocaoTonKhoTraVeCount = computed(() => baocaoTonKhoData.value.filter(item => item.loaiHang === 'Hàng trả về').length)
const baocaoTonKhoXuatNhamCount = computed(() => baocaoTonKhoData.value.filter(item => item.loaiHang === 'Hàng xuất nhầm').length)

// ==== STATE BÁO CÁO ĐẾM KHO ====
const baocaoDemKhoLoading = ref(false)
const baocaoDemKhoData = ref([])
const activeBaocaoDemKhoTab = ref('choduyet')
const selectedDemKhoReport = ref(null)

// ==== STATE BÁO CÁO ĐIỀU CHUYỂN ====
const dieuChuyenFromDate = ref(getLocalDateString())
const dieuChuyenToDate = ref(getLocalDateString())
const baocaoDieuChuyenData = ref([])
const baocaoDieuChuyenLoading = ref(false)

const fetchBaocaoDieuChuyen = async () => {
  if (!khohangInfo.value?.id) return
  baocaoDieuChuyenLoading.value = true
  try {
    const res = await $fetch(`${apiBase}/DieuChuyenNoiBo/Report/${khohangInfo.value.id}?fromDate=${dieuChuyenFromDate.value}&toDate=${dieuChuyenToDate.value}`)
    baocaoDieuChuyenData.value = res || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải báo cáo điều chuyển')
  } finally {
    baocaoDieuChuyenLoading.value = false
  }
}

const exportBaocaoDieuChuyenExcel = () => {
  if (!baocaoDieuChuyenData.value.length) {
    alert('Không có dữ liệu để xuất!')
    return
  }

  const exportData = []
  baocaoDieuChuyenData.value.forEach(lenh => {
    lenh.chiTiets.forEach(ct => {
      exportData.push({
        'Mã Lệnh': lenh.maLenh,
        'Thời gian tạo': new Date(lenh.thoiGianTao).toLocaleString('vi-VN'),
        'Thời gian HT': new Date(lenh.thoiGianHoanThanh).toLocaleString('vi-VN'),
        'Người thực hiện': lenh.nguoiHoanThanh,
        'Trạng thái': lenh.trangThai,
        'Mã SP': ct.maSanPham,
        'Tên SP': ct.tenSanPham,
        'Số lượng chẵn': ct.soLuongChan,
        'Số lượng lẻ': ct.soLuongLe,
        'Từ vị trí': ct.viTriDi,
        'Đến vị trí': ct.viTriDen,
        'NSX': ct.ngaySanXuat ? new Date(ct.ngaySanXuat).toLocaleDateString('vi-VN') : '',
        'HSD': ct.hanSuDung ? new Date(ct.hanSuDung).toLocaleDateString('vi-VN') : ''
      })
    })
  })

  const ws = XLSX.utils.json_to_sheet(exportData)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'BaoCaoDieuChuyen')
  XLSX.writeFile(wb, `BaoCaoDieuChuyen_${dieuChuyenFromDate.value}_den_${dieuChuyenToDate.value}.xlsx`)
}

const pendingDemKhoReports = computed(() => {
  return baocaoDemKhoData.value.filter(p => p.trangThai === 'Chờ duyệt')
})

const historyDemKhoReports = computed(() => {
  return baocaoDemKhoData.value.filter(p => p.trangThai !== 'Chờ duyệt')
})

const fetchBaocaoDemKho = async () => {
  if (!khohangInfo.value?.id) return
  baocaoDemKhoLoading.value = true
  try {
    const res = await $fetch(`${apiBase}/DemKho/Kho/${khohangInfo.value.id}`)
    baocaoDemKhoData.value = res
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải báo cáo đếm kho')
  } finally {
    baocaoDemKhoLoading.value = false
  }
}

const duyetDemKho = async (phieuId) => {
  if (!confirm('Bạn có chắc chắn muốn Duyệt phiếu đếm kho này? Tồn kho sẽ được điều chỉnh theo số chênh lệch.')) return
  
  try {
    await $fetch(`${apiBase}/DemKho/Duyet/${phieuId}?nguoiDuyet=${encodeURIComponent(nhanvienInfo.value?.tnv || 'Thủ kho')}`, {
      method: 'POST'
    })
    alert('Duyệt thành công!')
    selectedDemKhoReport.value = null
    fetchBaocaoDemKho()
  } catch (err) {
    console.error(err)
    alert('Lỗi khi duyệt phiếu đếm kho: ' + (err.data || err.message))
  }
}

const khongDuyetDemKho = async (phieuId) => {
  if (!confirm('Bạn có chắc chắn muốn KHÔNG DUYỆT phiếu này? Phiếu sẽ chuyển sang trạng thái Hủy.')) return
  
  try {
    await $fetch(`${apiBase}/DemKho/KhongDuyet/${phieuId}?nguoiDuyet=${encodeURIComponent(nhanvienInfo.value?.tnv || 'Thủ kho')}`, {
      method: 'POST'
    })
    alert('Đã hủy phiếu đếm kho!')
    selectedDemKhoReport.value = null
    fetchBaocaoDemKho()
  } catch (err) {
    console.error(err)
    alert('Lỗi khi hủy phiếu: ' + (err.data || err.message))
  }
}

const openDemKhoReportDetail = (phieu) => {
  selectedDemKhoReport.value = phieu
}

const getUniqueViTriList = (chiTiets) => {
  if (!chiTiets) return []
  // In the demkho list view, we already group or display viTri directly on PhieuDemKho.
  // Wait, in demkho table it was `item.viTri`!
  // So getUniqueViTriList is simple.
  const phieu = baocaoDemKhoData.value.find(p => p.chiTiets === chiTiets)
  if (phieu && phieu.viTri) {
    return [phieu.viTri]
  }
  return []
}

const closeDemKhoReportDetail = () => {
  selectedDemKhoReport.value = null
}

const baocaoTonKhoLoading = ref(false)

const fetchBaocaoTonKho = async () => {
  if (!khohangInfo.value?.id) return
  baocaoTonKhoLoading.value = true
  try {
    // 1. Sync TonKhoHienTai first
    await $fetch(`${apiBase}/Sync/TonKho/${khohangInfo.value.id}`, { method: 'POST' })
    
    // 2. Fetch the updated TonKhoHienTai
    const res = await $fetch(`${apiBase}/TonKhoHienTais/ByKhohang/${khohangInfo.value.id}`)
    baocaoTonKhoData.value = res || []

    // 3. Load products to ensure latest product info (including shelfLife)
    const sps = await $fetch(`${apiBase}/Sanphams/ByKhohang/${khohangInfo.value.id}`)
    productsList.value = sps || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải báo cáo tồn kho')
  } finally {
    baocaoTonKhoLoading.value = false
  }
}

const getDodColors = (item) => {
  if (item?.dodBgColor && item?.dodTextColor) {
    return { bg: item.dodBgColor, text: item.dodTextColor }
  }
  const lvl = (item?.dodLevel || '').toUpperCase()
  const txt = (item?.trangThaiDOD || '').toUpperCase()
  if (lvl === 'WRITE_OFF' || txt.includes('WRITE OFF') || txt.includes('HẾT HẠN')) {
    return { bg: '#7F1D1D', text: '#FFFFFF' }
  }
  if (lvl === 'DISPOSAL' || txt.includes('DISPOSAL') || txt.includes('HỦY')) {
    return { bg: '#FF0000', text: '#FFFFFF' }
  }
  if (lvl === 'CLEARANCE' || txt.includes('CLEARANCE') || txt.includes('EMERGENCY') || txt.includes('GIẢI PHÓNG')) {
    return { bg: '#FFFF00', text: '#000000' }
  }
  if (lvl === 'FOCUS' || txt.includes('FOCUS') || txt.includes('CHÚ TRỌNG') || txt.includes('LEVEL 2')) {
    return { bg: '#92D050', text: '#000000' }
  }
  if (lvl === 'UNKNOWN' || txt.includes('CHƯA CÓ DATE')) {
    return { bg: '#E2E8F0', text: '#475569' }
  }
  return { bg: '#00B050', text: '#FFFFFF' }
}

const getDodCellStyle = (item) => {
  const c = getDodColors(item)
  return { backgroundColor: c.bg, color: c.text }
}

const exportBaocaoTonKhoExcel = async () => {
  if (filteredBaocaoTonKhoData.value.length === 0) return

  if (baocaoTonKhoActiveTab.value === 'Thành phẩm') {
    try {
      const ExcelJSModule = await import('exceljs')
      const ExcelJS = ExcelJSModule.default || ExcelJSModule
      const wb = new ExcelJS.Workbook()
      const ws = wb.addWorksheet('BaoCaoTonKho')

      ws.columns = [
        { width: 14 }, // A: VỊ TRÍ
        { width: 12 }, // B: MÃ HÀNG
        { width: 38 }, // C: TÊN SẢN PHẨM
        { width: 16 }, // D: HẠN SỬ DỤNG
        { width: 14 }, // E: % HẠN SỬ DỤNG CÒN LẠI
        { width: 14 }, // F: SỐ LƯỢNG PALLET CHẴN
        { width: 12 }, // G: SỐ THÙNG LẺ
        { width: 14 }, // H: ĐỊNH LƯỢNG (CS/PL)
        { width: 12 }, // I: TỔNG
        { width: 18 }, // J: GHI CHÚ
        { width: 22 }, // K: TRẠNG THÁI D.O.D
        { width: 16 }, // L: TRẠNG THÁI HOLD
        { width: 16 }, // M: NGÀY SẢN XUẤT
        { width: 14 }, // N: Shelf life (ngày)
        { width: 12 }, // O: DÃY HÀNG
        { width: 14 }  // P: STT DÃY HÀNG
      ]

      const thinBlackBorder = {
        top: { style: 'thin', color: { argb: 'FF000000' } },
        left: { style: 'thin', color: { argb: 'FF000000' } },
        bottom: { style: 'thin', color: { argb: 'FF000000' } },
        right: { style: 'thin', color: { argb: 'FF000000' } }
      }
      const bannerBlueFill = {
        type: 'pattern',
        pattern: 'solid',
        fgColor: { argb: 'FFBDD7EE' }
      }
      const headerBlueFill = {
        type: 'pattern',
        pattern: 'solid',
        fgColor: { argb: 'FF9BC2E6' }
      }

      // Row 1: Light-blue header banner (Logo A1:C1, Title D1:O1, Right box P1)
      ws.getRow(1).height = 48
      ws.mergeCells('A1:C1')
      ws.mergeCells('D1:O1')
      ws.getCell('D1').value = 'BÁO CÁO TỒN KHO'
      ws.getCell('D1').font = { name: 'Calibri', size: 18, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('D1').alignment = { vertical: 'middle', horizontal: 'left', indent: 1 }
      for (let col = 1; col <= 16; col++) {
        const cell = ws.getCell(1, col)
        cell.fill = bannerBlueFill
        cell.border = thinBlackBorder
      }

      try {
        const logoResp = await fetch('/logo-thanhmy.png')
        if (logoResp.ok) {
          const logoBuffer = await logoResp.arrayBuffer()
          const logoId = wb.addImage({ buffer: logoBuffer, extension: 'png' })
          ws.addImage(logoId, {
            tl: { col: 0.45, row: 0.08 },
            ext: { width: 215, height: 49 }
          })
        }
      } catch (logoErr) {
        console.warn('Không thể tải logo cho file Excel:', logoErr)
      }

      // Row 2: TM.WH.FO.04
      ws.getRow(2).height = 20
      ws.mergeCells('L2:N2')
      ws.getCell('L2').value = 'TM.WH.FO.04'
      ws.getCell('L2').font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('L2').alignment = { vertical: 'middle', horizontal: 'center' }

      // Row 3: Bordered date strip
      ws.getRow(3).height = 20
      ws.mergeCells('A3:D3')
      ws.mergeCells('F3:L3')
      ws.mergeCells('M3:P3')
      ws.getCell('M3').value = baocaoTonKhoDateEn.value
      ws.getCell('M3').font = { name: 'Calibri', size: 10, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('M3').alignment = { vertical: 'middle', horizontal: 'left', indent: 1 }
      for (let col = 1; col <= 16; col++) {
        ws.getCell(3, col).border = thinBlackBorder
      }

      // Row 4: Table Headers (16 columns)
      ws.getRow(4).height = 36
      const headers = [
        'VỊ TRÍ',
        'MÃ HÀNG',
        'TÊN SẢN PHẨM',
        'HẠN SỬ DỤNG',
        '% HẠN SỬ DỤNG CÒN LẠI',
        'SỐ LƯỢNG PALLET CHẴN',
        'SỐ THÙNG LẺ',
        'ĐỊNH LƯỢNG (CS/PL)',
        'TỔNG',
        'GHI CHÚ',
        'TRẠNG THÁI D.O.D',
        'TRẠNG THÁI HOLD',
        'NGÀY SẢN XUẤT',
        'Shelf life (ngày)',
        'DÃY HÀNG',
        'STT DÃY HÀNG'
      ]
      headers.forEach((text, idx) => {
        const cell = ws.getCell(4, idx + 1)
        cell.value = text
        cell.fill = headerBlueFill
        cell.font = { name: 'Calibri', size: 10, bold: true, color: { argb: 'FF000000' } }
        cell.alignment = { vertical: 'middle', horizontal: 'center', wrapText: true }
        cell.border = thinBlackBorder
      })

      // Rows 5+: Data
      const dataStartRow = 5
      filteredBaocaoTonKhoData.value.forEach((item, idx) => {
        const rowNum = dataStartRow + idx
        ws.getRow(rowNum).height = 20
        const { day, stt } = parseViTri(item.viTri)
        const tenSP = item.tenSanPham || productsList.value.find(p => p.maSanPham === item.maHang)?.tenSanPham || ''
        const shelfLifeVal = getProductShelfLife(item)
        const values = [
          item.viTri || '',
          item.maHang || '',
          tenSP,
          item.hanSuDung ? new Date(item.hanSuDung).toLocaleDateString('vi-VN') : '',
          getRemainingShelfLifePercentage(item.ngaySanXuat, item.hanSuDung),
          item.soLuongPalletChan !== null && item.soLuongPalletChan !== undefined && Number(item.soLuongPalletChan) !== 0 ? Number(item.soLuongPalletChan) : null,
          item.soThungLe !== null && item.soThungLe !== undefined && Number(item.soThungLe) !== 0 ? Number(item.soThungLe) : null,
          item.dinhLuong !== null && item.dinhLuong !== undefined && Number(item.dinhLuong) !== 0 ? Number(item.dinhLuong) : null,
          item.tong !== null && item.tong !== undefined && Number(item.tong) !== 0 ? Number(item.tong) : null,
          item.ghiChu || (item.isHold ? item.holdNote : '') || '',
          item.trangThaiDOD || 'Normal / Bình thường',
          item.isHold ? 'Hold' : 'UnHold',
          item.ngaySanXuat ? new Date(item.ngaySanXuat).toLocaleDateString('vi-VN') : '',
          shelfLifeVal !== '' ? Number(shelfLifeVal) : null,
          day,
          stt
        ]

        const dodColors = getDodColors(item)
        const dodBgArgb = 'FF' + dodColors.bg.replace('#', '').toUpperCase()
        const dodTextArgb = 'FF' + dodColors.text.replace('#', '').toUpperCase()

        values.forEach((val, cIdx) => {
          const cell = ws.getCell(rowNum, cIdx + 1)
          cell.value = val
          cell.font = {
            name: 'Calibri',
            size: 10,
            bold: cIdx === 0 || cIdx === 1 || cIdx === 3 || cIdx === 4 || cIdx === 10 || (cIdx === 11 && item.isHold),
            color: { argb: cIdx === 10 ? dodTextArgb : (cIdx === 11 && item.isHold ? 'FFFFFFFF' : 'FF000000') }
          }
          if (cIdx === 10) {
            cell.fill = {
              type: 'pattern',
              pattern: 'solid',
              fgColor: { argb: dodBgArgb }
            }
          } else if (cIdx === 11 && item.isHold) {
            cell.fill = {
              type: 'pattern',
              pattern: 'solid',
              fgColor: { argb: 'FFDC2626' }
            }
          }
          cell.border = thinBlackBorder
          if (cIdx === 10) {
            cell.alignment = { vertical: 'middle', horizontal: 'left', indent: 1 }
          } else if (cIdx === 11) {
            cell.alignment = { vertical: 'middle', horizontal: 'center' }
          } else if (cIdx === 0 || cIdx === 2 || cIdx === 9 || cIdx === 14 || cIdx === 15) {
            cell.alignment = { vertical: 'middle', horizontal: 'left' }
          } else {
            cell.alignment = { vertical: 'middle', horizontal: 'right' }
          }
          if (cIdx === 5 || cIdx === 6 || cIdx === 7 || cIdx === 8 || cIdx === 13) {
            cell.numFmt = '#,##0'
          }
        })
      })

      const buffer = await wb.xlsx.writeBuffer()
      const blob = new Blob([buffer], {
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
      })
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `BaoCaoTonKho_Nuoc_${new Date().toISOString().slice(0, 10)}.xlsx`
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      URL.revokeObjectURL(url)
    } catch (err) {
      console.error('Lỗi xuất Excel báo cáo tồn kho nước:', err)
      alert('Lỗi khi xuất file Excel báo cáo tồn kho nước')
    }
    return
  }

  if (baocaoTonKhoActiveTab.value === 'Vỏ') {
    try {
      const ExcelJSModule = await import('exceljs')
      const ExcelJS = ExcelJSModule.default || ExcelJSModule
      const wb = new ExcelJS.Workbook()
      const ws = wb.addWorksheet('BaoCaoTonKho')

      ws.columns = [
        { width: 28 }, // A: Vị trí
        { width: 14 }, // B: Mã hàng
        { width: 34 }, // C: Tên hàng
        { width: 10 }, // D: Chẵn
        { width: 12 }, // E: Lẻ
        { width: 12 }, // F: Định lượng
        { width: 14 }, // G: Tổng
        { width: 16 }, // H: GHI CHÚ
        { width: 16 }, // I: Trạng thái Hold
        { width: 4 },  // J: Spacer
        { width: 16 }, // K: BẢNG TỔNG - Mã hàng
        { width: 16 }  // L: BẢNG TỔNG - Số lượng
      ]

      const thinBlackBorder = {
        top: { style: 'thin', color: { argb: 'FF000000' } },
        left: { style: 'thin', color: { argb: 'FF000000' } },
        bottom: { style: 'thin', color: { argb: 'FF000000' } },
        right: { style: 'thin', color: { argb: 'FF000000' } }
      }
      const greenHeaderFill = {
        type: 'pattern',
        pattern: 'solid',
        fgColor: { argb: 'FF70AD47' }
      }

      // Row 1: Logo (A1:B1) + Title (C1:L1)
      ws.getRow(1).height = 50
      ws.mergeCells('A1:B1')
      ws.mergeCells('C1:L1')
      ws.getCell('C1').value = 'BÁO CÁO TỒN KHO'
      ws.getCell('C1').font = { name: 'Calibri', size: 16, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('C1').alignment = { vertical: 'middle', horizontal: 'left', indent: 1 }
      for (let col = 1; col <= 12; col++) {
        ws.getCell(1, col).border = thinBlackBorder
      }

      try {
        const logoResp = await fetch('/logo-thanhmy.png')
        if (logoResp.ok) {
          const logoBuffer = await logoResp.arrayBuffer()
          const logoId = wb.addImage({ buffer: logoBuffer, extension: 'png' })
          ws.addImage(logoId, {
            tl: { col: 0.08, row: 0.08 },
            ext: { width: 225, height: 51 }
          })
        }
      } catch (logoErr) {
        console.warn('Không thể tải logo cho file Excel:', logoErr)
      }

      // Row 2: Form code TM.WH.FO.04
      ws.getRow(2).height = 20
      ws.getCell('L2').value = 'TM.WH.FO.04'
      ws.getCell('L2').font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('L2').alignment = { vertical: 'middle', horizontal: 'right' }

      // Row 3: Ngày báo cáo
      ws.getRow(3).height = 20
      ws.getCell('A3').value = 'Ngày báo cáo:'
      ws.getCell('A3').font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('A3').alignment = { vertical: 'middle', horizontal: 'left' }
      ws.getCell('B3').value = baocaoTonKhoDateShort.value
      ws.getCell('B3').font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
      ws.getCell('B3').alignment = { vertical: 'middle', horizontal: 'left' }

      // Row 4: BẢNG TỔNG title
      ws.getRow(4).height = 22
      ws.mergeCells('K4:L4')
      ws.getCell('K4').value = 'BẢNG TỔNG'
      ws.getCell('K4').font = { name: 'Calibri', size: 13, bold: true, color: { argb: 'FFC00000' } }
      ws.getCell('K4').alignment = { vertical: 'middle', horizontal: 'left' }

      // Row 5: Table Headers
      ws.getRow(5).height = 30
      const mainHeaders = ['Vị trí', 'Mã hàng', 'Tên hàng', 'Chẵn', 'Lẻ', 'Định lượng', 'Tổng', 'GHI CHÚ', 'Trạng thái Hold']
      mainHeaders.forEach((text, idx) => {
        const cell = ws.getCell(5, idx + 1)
        cell.value = text
        cell.fill = greenHeaderFill
        cell.font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
        cell.alignment = { vertical: 'middle', horizontal: 'center', wrapText: true }
        cell.border = thinBlackBorder
      })

      const summaryHeaders = ['Mã hàng', 'Số lượng']
      summaryHeaders.forEach((text, idx) => {
        const cell = ws.getCell(5, 11 + idx)
        cell.value = text
        cell.fill = greenHeaderFill
        cell.font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
        cell.alignment = { vertical: 'middle', horizontal: 'center', wrapText: true }
        cell.border = thinBlackBorder
      })

      // Rows 6+: Main Vỏ data
      const dataStartRow = 6
      filteredBaocaoTonKhoData.value.forEach((item, idx) => {
        const rowNum = dataStartRow + idx
        const row = ws.getRow(rowNum)
        row.height = 20

        const tenHang = item.tenSanPham || productsList.value.find(p => p.maSanPham === item.maHang)?.tenSanPham || ''
        const chanVal = item.soLuongPalletChan !== null && item.soLuongPalletChan !== undefined && Number(item.soLuongPalletChan) !== 0
          ? Number(item.soLuongPalletChan)
          : null
        const leVal = item.soThungLe !== null && item.soThungLe !== undefined && Number(item.soThungLe) !== 0
          ? Number(item.soThungLe)
          : null
        const dinhLuongVal = item.dinhLuong !== null && item.dinhLuong !== undefined && Number(item.dinhLuong) !== 0
          ? Number(item.dinhLuong)
          : null
        const tongVal = Number(item.tong) || 0

        const values = [
          item.viTri || '',
          item.maHang || '',
          tenHang,
          chanVal,
          leVal,
          dinhLuongVal,
          tongVal,
          item.ghiChu || (item.isHold ? item.holdNote : '') || '',
          item.isHold ? 'Hold' : 'UnHold'
        ]

        values.forEach((val, cIdx) => {
          const cell = ws.getCell(rowNum, cIdx + 1)
          cell.value = val
          cell.font = {
            name: 'Calibri',
            size: 11,
            bold: cIdx === 1 || (cIdx === 8 && item.isHold),
            color: { argb: cIdx === 8 && item.isHold ? 'FFFFFFFF' : 'FF000000' }
          }
          if (cIdx === 8 && item.isHold) {
            cell.fill = {
              type: 'pattern',
              pattern: 'solid',
              fgColor: { argb: 'FFDC2626' }
            }
          }
          cell.border = thinBlackBorder
          if (cIdx === 0 || cIdx === 2 || cIdx === 7) {
            cell.alignment = { vertical: 'middle', horizontal: 'left' }
          } else if (cIdx === 8) {
            cell.alignment = { vertical: 'middle', horizontal: 'center' }
          } else {
            cell.alignment = { vertical: 'middle', horizontal: 'right' }
          }
          if (cIdx === 3 || cIdx === 4 || cIdx === 5) {
            cell.numFmt = '#,##0'
          } else if (cIdx === 6) {
            cell.numFmt = '#,##0;-#,##0;"-"'
          }
        })
      })

      const dataEndRow = Math.max(dataStartRow, dataStartRow + filteredBaocaoTonKhoData.value.length - 1)

      // Rows 6+: BẢNG TỔNG data
      baocaoTonKhoVoSummary.value.forEach((sumItem, idx) => {
        const rowNum = dataStartRow + idx
        if (!ws.getRow(rowNum).height) {
          ws.getRow(rowNum).height = 20
        }

        const codeCell = ws.getCell(rowNum, 11)
        codeCell.value = sumItem.maHang
        codeCell.font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
        codeCell.alignment = { vertical: 'middle', horizontal: 'right' }
        codeCell.border = thinBlackBorder

        const qtyCell = ws.getCell(rowNum, 12)
        qtyCell.value = {
          formula: `SUMIF($B$${dataStartRow}:$B$${dataEndRow}, K${rowNum}, $G$${dataStartRow}:$G$${dataEndRow})`,
          result: sumItem.soLuong
        }
        qtyCell.font = { name: 'Calibri', size: 11, bold: true, color: { argb: 'FF000000' } }
        qtyCell.alignment = { vertical: 'middle', horizontal: 'right' }
        qtyCell.numFmt = '#,##0;-#,##0;"-"'
        qtyCell.border = thinBlackBorder
      })

      const buffer = await wb.xlsx.writeBuffer()
      const blob = new Blob([buffer], {
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
      })
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = `BaoCaoTonKho_${baocaoTonKhoActiveTab.value}_${new Date().toISOString().slice(0, 10)}.xlsx`
      document.body.appendChild(link)
      link.click()
      document.body.removeChild(link)
      URL.revokeObjectURL(url)
    } catch (err) {
      console.error('Lỗi xuất Excel báo cáo tồn kho vỏ:', err)
      alert('Lỗi khi xuất file Excel báo cáo tồn kho vỏ')
    }
    return
  }

  const dataToExport = filteredBaocaoTonKhoData.value.map(item => {
    const { day, stt } = parseViTri(item.viTri)
    return {
      'VỊ TRÍ': item.viTri,
      'MÃ HÀNG': item.maHang,
      'TÊN SẢN PHẨM': item.tenSanPham,
      'HẠN SỬ DỤNG': item.hanSuDung ? new Date(item.hanSuDung).toLocaleDateString('vi-VN') : '',
      '% HẠN SỬ DỤNG CÒN LẠI': getRemainingShelfLifePercentage(item.ngaySanXuat, item.hanSuDung),
      'SỐ LƯỢNG PALLET CHẴN': item.soLuongPalletChan !== null && item.soLuongPalletChan !== 0 ? item.soLuongPalletChan : '',
      'SỐ THÙNG LẺ': item.soThungLe !== null && item.soThungLe !== 0 ? item.soThungLe : '',
      'ĐỊNH LƯỢNG (CS/PL)': item.dinhLuong !== null && item.dinhLuong !== 0 ? item.dinhLuong : '',
      'TỔNG': item.tong !== null && item.tong !== 0 ? item.tong : '',
      'GHI CHÚ': item.ghiChu || (item.isHold ? item.holdNote : '') || '',
      'TRẠNG THÁI D.O.D': item.trangThaiDOD || 'NORMAL-BÌNH THƯỜNG',
      'TRẠNG THÁI HOLD': item.isHold ? 'Hold' : 'UnHold',
      'NGÀY SẢN XUẤT': item.ngaySanXuat ? new Date(item.ngaySanXuat).toLocaleDateString('vi-VN') : '',
      'Shelf life (ngày)': getProductShelfLife(item),
      'DÃY HÀNG': day,
      'STT DÃY HÀNG': stt
    }
  })

  const ws = XLSX.utils.json_to_sheet(dataToExport)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, "BaoCaoTonKho")
  XLSX.writeFile(wb, `BaoCaoTonKho_${baocaoTonKhoActiveTab.value}_${new Date().toISOString().slice(0,10)}.xlsx`)
}

const exportBaocaoNhapXuatExcel = async () => {
  if (baocaoNhapXuatData.value.length === 0) return
  
  const headers = ['THỜI GIAN', 'LOẠI', 'MÃ HÀNG', 'TÊN SẢN PHẨM', 'VỊ TRÍ', 'SỐ LƯỢNG', 'ĐVT', 'SỐ LƯỢNG CHẴN', 'SỐ LƯỢNG LẺ', 'SỐ XE', 'CHỨNG TỪ', 'NGƯỜI THAO TÁC']
  const rows = baocaoNhapXuatData.value.map(item => {
    const chanLe = getPhatSinhChanLe(item)
    return [
      formatDate(item.thoiGian, true),
      item.loaiPhatSinh,
      item.maSanPham,
      item.tenSanPham,
      item.viTri,
      getPhatSinhSoLuong(item),
      getPhatSinhDonViTinh(item),
      chanLe.chan,
      chanLe.le,
      item.sothe || '',
      item.soSTO || item.soShipment || '',
      item.tenNhanVien || item.user || ''
    ]
  })
  
  const worksheet = XLSX.utils.aoa_to_sheet([headers, ...rows])
  const workbook = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(workbook, worksheet, "BaoCaoNhapXuat")
  
  const excelBuffer = XLSX.write(workbook, { bookType: 'xlsx', type: 'array' })
  const blob = new Blob([excelBuffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
  
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = `BaoCaoNhapXuat_${khohangInfo.value?.name}_${nhapxuatDate.value}.xlsx`
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  URL.revokeObjectURL(url)
}

const formatDate = (dateStr, includeTime = false) => {
  if (!dateStr) return '-'
  if (typeof dateStr === 'string' && dateStr.endsWith('Z')) {
    dateStr = dateStr.slice(0, -1)
  }
  const date = new Date(dateStr)
  const d = date.getDate().toString().padStart(2, '0')
  const m = (date.getMonth() + 1).toString().padStart(2, '0')
  const y = date.getFullYear()
  if (!includeTime) return `${d}/${m}/${y}`
  const hh = date.getHours().toString().padStart(2, '0')
  const mm = date.getMinutes().toString().padStart(2, '0')
  return `${hh}:${mm} ${d}/${m}/${y}`
}

const updateStatus = async (id, newStatus, xe = null) => {
  if (newStatus === 2 && xe) {
    const hasXuat = hasChungTuType(xe, 'Xuất hàng') || hasChungTuType(xe, 'Xuất khách hàng') || hasChungTuType(xe, 'Xuất trung chuyển')
    const hasNhap = hasChungTuType(xe, 'Nhập hàng') || hasChungTuType(xe, 'Nhập trung chuyển')
    const hasVo = hasChungTuType(xe, 'Nhập vỏ')
    const hasTraVe = hasChungTuType(xe, 'Nhập hàng trả về')

    if (hasXuat && !xe.xuatKho_Time && !xe.hasPhieuXuatHang) {
      alert("Vui lòng hoàn tất xuất hàng (ở mục Xuất hàng) để xe chuyển sang danh sách Phiếu cẩu hàng xuất trước khi Hoàn tất!")
      return
    }
    if (hasNhap && !xe.nhapKho_Time && !xe.hasPhieuNhapHang) {
      alert("Vui lòng hoàn tất nhập hàng (ở mục Nhập hàng) để xe chuyển sang danh sách Phiếu cẩu hàng nhập trước khi Hoàn tất!")
      return
    }
    if (hasVo && !xe.hasPhieuVo) {
      alert("Vui lòng hoàn tất nhập vỏ (ở mục Nhập vỏ) để lập Phiếu cẩu vỏ trước khi Hoàn tất!")
      return
    }
    if (hasTraVe && !xe.hasPhieuTraVe) {
      alert("Vui lòng hoàn tất nhập hàng trả về (ở mục Nhập hàng trả về) để lập Phiếu cẩu hàng trả về trước khi Hoàn tất!")
      return
    }
    if (!hasXuat && !hasNhap && !hasVo && !hasTraVe && xe.lyDoVaoKho) {
      if (xe.lyDoVaoKho.toLowerCase().includes('xuất') && !xe.xuatKho_Time) {
        alert("Vui lòng hoàn tất xuất hàng (ở mục Xuất hàng) trước khi Hoàn tất!")
        return
      }
      if (xe.lyDoVaoKho.toLowerCase().includes('nhập') && !xe.nhapKho_Time) {
        alert("Vui lòng hoàn tất nhập hàng (ở mục Nhập hàng) trước khi Hoàn tất!")
        return
      }
    }
  }

  if (!await confirm('Xác nhận cập nhật trạng thái?')) return
  try {
    await $fetch(`${apiBase}/Danhsachxetrongkho/update-status/${id}`, {
      method: 'POST',
      body: newStatus
    })
    fetchData()
  } catch (err) {
    alert(err.response?._data?.message || 'Có lỗi xảy ra')
  }
}

const updateChangBuoc = async (id) => {
  if (!await confirm('Xác nhận xe đã chằng buộc an toàn?')) return
  try {
    await $fetch(`${apiBase}/Danhsachxetrongkho/update-changbuoc/${id}`, {
      method: 'POST'
    })
    fetchData()
  } catch (err) {
    alert(err.response?._data?.message || 'Có lỗi xảy ra')
  }
}

const logout = async () => {
  if (process.client) {
    localStorage.removeItem('employee_info')
    localStorage.removeItem('employee_khohang')
  }
  router.push('/')
}

onMounted(() => {
  if (process.client) {
    const infoStr = localStorage.getItem('employee_info')
    const khoStr = localStorage.getItem('employee_khohang')
    
    if (infoStr && khoStr) {
      nhanvienInfo.value = JSON.parse(infoStr)
      khohangInfo.value = JSON.parse(khoStr)
      fetchData(true)
      
      // Setup background fetch without loading blink
      const fetchInterval = setInterval(() => {
        fetchData(false)
      }, 30000)
      
      // Local clock interval for UI timer
      const clockInterval = setInterval(() => {
        now.value = new Date()
      }, 1000)
      
      onUnmounted(() => {
        clearInterval(fetchInterval)
        clearInterval(clockInterval)
      })
    } else {
      router.push('/')
    }
  }
})
</script>

<style scoped>
.custom-scrollbar::-webkit-scrollbar {
  height: 4px;
}
.custom-scrollbar::-webkit-scrollbar-track {
  background: #f1f5f9; 
}
.custom-scrollbar::-webkit-scrollbar-thumb {
  background: #cbd5e1; 
  border-radius: 4px;
}
.custom-scrollbar::-webkit-scrollbar-thumb:hover {
  background: #94a3b8; 
}
</style>
