<template>
  <div class="flex flex-col h-full overflow-hidden bg-white">
    <!-- Top Header -->
    <div class="px-6 py-4 border-b border-slate-200 bg-slate-50 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3 shrink-0">
      <div>
        <h2 class="text-xl font-bold text-slate-800">Scan chứng từ</h2>
        <p class="text-xs sm:text-sm text-slate-500 mt-0.5">
          Tra cứu chuyến xe và đính kèm chứng từ nhập xuất của kho (ảnh / PDF)
        </p>
      </div>
      <div class="flex items-center gap-2 text-xs text-slate-500">
        <span
          v-if="isInitialInYardView"
          class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-blue-50 text-blue-700 font-semibold border border-blue-200"
        >
          <span class="w-2 h-2 rounded-full bg-blue-500"></span>
          Đang hiển thị xe trong sân ({{ vehicles.length }})
        </span>
        <span
          v-else
          class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-slate-100 text-slate-700 font-semibold border border-slate-200"
        >
          Kết quả tìm kiếm: {{ vehicles.length }} chuyến
        </span>
      </div>
    </div>

    <!-- Filter Panel -->
    <div class="px-6 py-4 border-b border-slate-200 bg-white shrink-0 space-y-3">
      <!-- Hàng 1: Kho hàng | Trạng thái nhập xuất | Thời gian | Trạng thái chứng từ -->
      <div class="flex flex-wrap items-end gap-3">
        <!-- Kho hàng (mặc định kho của user, không cho chọn) -->
        <div class="w-full sm:w-36">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Kho hàng</label>
          <input
            type="text"
            :value="khohangName || 'Kho hiện tại'"
            disabled
            class="w-full px-3 py-2 border border-slate-200 rounded-lg text-sm bg-slate-100 text-slate-600 font-semibold cursor-not-allowed"
          />
        </div>

        <!-- Trạng thái nhập xuất -->
        <div class="w-full sm:w-48">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Trạng thái nhập xuất</label>
          <select
            v-model="selectedTrangThai"
            class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm bg-white font-medium text-slate-700 focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="all">Tất cả</option>
            <option value="trongsan">Trong sân</option>
            <option value="hoanthanh">Đã hoàn thành</option>
          </select>
        </div>

        <!-- Thời gian -->
        <div class="w-full sm:w-auto sm:min-w-[270px] flex-1 max-w-sm">
          <div class="flex items-center justify-between gap-2 mb-1">
            <label class="text-xs font-semibold text-slate-600 uppercase">Thời gian</label>
            <div class="inline-flex rounded-md border border-slate-200 bg-slate-50 p-0.5 text-[11px]">
              <button
                type="button"
                @click="dateMode = 'single'"
                :class="dateMode === 'single' ? 'bg-white text-blue-600 font-bold shadow-sm' : 'text-slate-500 hover:text-slate-700'"
                class="px-2 py-0.5 rounded transition-colors"
              >
                Theo ngày
              </button>
              <button
                type="button"
                @click="dateMode = 'range'"
                :class="dateMode === 'range' ? 'bg-white text-blue-600 font-bold shadow-sm' : 'text-slate-500 hover:text-slate-700'"
                class="px-2 py-0.5 rounded transition-colors"
              >
                Từ ngày - Đến ngày
              </button>
            </div>
          </div>
          <div v-if="dateMode === 'single'">
            <input
              type="date"
              v-model="singleDate"
              class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>
          <div v-else class="grid grid-cols-2 gap-2">
            <input
              type="date"
              v-model="fromDate"
              class="w-full px-2.5 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              title="Từ ngày"
            />
            <input
              type="date"
              v-model="toDate"
              class="w-full px-2.5 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              title="Đến ngày"
            />
          </div>
        </div>

        <!-- Trạng thái lưu chứng từ -->
        <div class="w-full sm:w-48">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Trạng thái chứng từ</label>
          <select
            v-model="selectedTrangThaiChungTu"
            class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm bg-white font-medium text-slate-700 focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="all">Tất cả</option>
            <option value="da_dinh_kem">Đã đính kèm</option>
            <option value="chua_dinh_kem">Chưa đính kèm</option>
          </select>
        </div>
      </div>

      <!-- Hàng 2: Số xe | Số Shipment | Số STO -->
      <div class="flex flex-wrap items-end gap-3">
        <!-- Số xe -->
        <div class="w-full sm:w-44">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Số xe</label>
          <div class="relative">
            <input
              v-model="bienSoInput"
              type="text"
              placeholder="Tất cả"
              @keyup.enter="handleSearch"
              class="w-full px-3 py-2 pr-7 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 uppercase placeholder:normal-case"
            />
            <button
              v-if="bienSoInput"
              type="button"
              @click="bienSoInput = ''"
              class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600"
              title="Xóa"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
            </button>
          </div>
        </div>

        <!-- Số Shipment + nút >> -->
        <div class="w-full sm:w-60">
          <div class="flex items-center justify-between mb-1">
            <label class="block text-xs font-semibold text-slate-600 uppercase">Số Shipment</label>
            <span v-if="shipmentCount > 1" class="text-[10px] font-bold px-1.5 py-0.5 rounded bg-blue-100 text-blue-700">
              {{ shipmentCount }} mã
            </span>
          </div>
          <div class="flex items-center gap-1.5">
            <div class="relative flex-1 min-w-0">
              <input
                v-model="soShipmentInput"
                type="text"
                placeholder="Tất cả"
                @keyup.enter="handleSearch"
                class="w-full px-3 py-2 pr-7 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
              <button
                v-if="soShipmentInput"
                type="button"
                @click="soShipmentInput = ''"
                class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600"
                title="Xóa"
              >
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
              </button>
            </div>
            <button
              type="button"
              @click="openMultiInputModal('shipment')"
              class="px-2.5 py-2 border border-slate-300 rounded-lg bg-slate-50 hover:bg-blue-50 hover:border-blue-400 hover:text-blue-700 text-slate-700 text-xs font-bold transition-colors shrink-0"
              title="Nhập nhiều số Shipment (cách nhau bằng dấu ; hoặc ,)"
            >
              &gt;&gt;
            </button>
          </div>
        </div>

        <!-- Số STO + nút >> -->
        <div class="w-full sm:w-60">
          <div class="flex items-center justify-between mb-1">
            <label class="block text-xs font-semibold text-slate-600 uppercase">Số STO</label>
            <span v-if="stoCount > 1" class="text-[10px] font-bold px-1.5 py-0.5 rounded bg-indigo-100 text-indigo-700">
              {{ stoCount }} mã
            </span>
          </div>
          <div class="flex items-center gap-1.5">
            <div class="relative flex-1 min-w-0">
              <input
                v-model="soSTOInput"
                type="text"
                placeholder="Tất cả"
                @keyup.enter="handleSearch"
                class="w-full px-3 py-2 pr-7 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
              <button
                v-if="soSTOInput"
                type="button"
                @click="soSTOInput = ''"
                class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600"
                title="Xóa"
              >
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
              </button>
            </div>
            <button
              type="button"
              @click="openMultiInputModal('sto')"
              class="px-2.5 py-2 border border-slate-300 rounded-lg bg-slate-50 hover:bg-indigo-50 hover:border-indigo-400 hover:text-indigo-700 text-slate-700 text-xs font-bold transition-colors shrink-0"
              title="Nhập nhiều số STO (cách nhau bằng dấu ; hoặc ,)"
            >
              &gt;&gt;
            </button>
          </div>
        </div>
      </div>

      <!-- Hàng nút Tìm kiếm (trái) và Download file scan (phải) -->
      <div class="flex flex-wrap items-center justify-between gap-2 pt-0.5">
        <div class="flex flex-wrap items-center gap-2">
          <button
            type="button"
            @click="handleSearch"
            :disabled="loading"
            class="px-5 py-2 bg-blue-600 hover:bg-blue-700 disabled:opacity-60 text-white rounded-lg font-bold text-sm shadow-sm flex items-center justify-center gap-2 transition-colors whitespace-nowrap"
          >
            <svg v-if="loading" class="w-4 h-4 animate-spin shrink-0" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
            </svg>
            <svg v-else class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.2" d="M21 21l-4.35-4.35M17 11A6 6 0 115 11a6 6 0 0112 0z" />
            </svg>
            <span>{{ loading ? 'Đang tìm...' : 'Tìm kiếm' }}</span>
          </button>

          <button
            v-if="!isInitialInYardView"
            type="button"
            @click="resetToInYard"
            :disabled="loading"
            class="px-3.5 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-lg font-semibold text-sm transition-colors"
          >
            Xe đang trong sân
          </button>
        </div>

        <button
          type="button"
          @click="downloadScanPackage"
          :disabled="vehicles.length === 0 || downloading"
          class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 disabled:bg-slate-200 disabled:text-slate-400 disabled:cursor-not-allowed text-white rounded-lg font-bold text-sm shadow-sm flex items-center justify-center gap-2 transition-colors whitespace-nowrap"
          :title="vehicles.length === 0 ? 'Chưa có kết quả để tải xuống' : 'Tải xuống file Excel danh sách và toàn bộ file chứng từ đính kèm'"
        >
          <svg v-if="downloading" class="w-4 h-4 animate-spin shrink-0" fill="none" viewBox="0 0 24 24">
            <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
            <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
          </svg>
          <svg v-else class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
          </svg>
          <span>{{ downloading ? 'Đang nén file...' : 'Download file scan' }}</span>
        </button>
      </div>
    </div>

    <!-- Hidden shared inputs for direct row attachment -->
    <input
      v-if="isMobileOrTablet"
      ref="cameraInputRef"
      type="file"
      accept="image/*"
      capture="environment"
      class="hidden"
      @change="onFilesSelected"
    />
    <input
      ref="fileInputRef"
      type="file"
      accept="image/*,application/pdf,.pdf"
      multiple
      class="hidden"
      @change="onFilesSelected"
    />

    <!-- Content Area -->
    <div class="flex-1 overflow-auto p-4 sm:p-6 bg-slate-50/50">
      <!-- Loading -->
      <div v-if="loading" class="py-16 flex flex-col items-center justify-center text-slate-500">
        <div class="animate-spin rounded-full h-9 w-9 border-b-2 border-blue-600 mb-3"></div>
        <p class="text-sm font-medium">Đang tải danh sách chuyến xe...</p>
      </div>

      <!-- Empty -->
      <div v-else-if="vehicles.length === 0" class="py-16 text-center bg-white rounded-xl border border-slate-200">
        <svg class="w-12 h-12 text-slate-300 mx-auto mb-3" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
        </svg>
        <p class="text-slate-600 font-semibold">Không tìm thấy chuyến xe nào</p>
        <p class="text-xs text-slate-400 mt-1">Thử thay đổi điều kiện lọc và bấm Tìm kiếm lại.</p>
      </div>

      <!-- List -->
      <template v-else>
        <!-- Mobile / Tablet Card View -->
        <div class="grid grid-cols-1 gap-3 lg:hidden">
          <div
            v-for="(xe, idx) in vehicles"
            :key="'card-' + xe.id"
            class="bg-white rounded-xl border border-slate-200 shadow-sm p-4 space-y-3"
          >
            <div class="flex items-start justify-between gap-2">
              <div>
                <div class="flex items-center gap-2">
                  <span class="text-xs font-bold text-slate-400">#{{ idx + 1 }}</span>
                  <span class="text-base font-bold text-slate-900">{{ xe.bienSo }}</span>
                  <span class="text-xs px-2 py-0.5 rounded bg-slate-100 text-slate-600 font-mono">{{ xe.sothe }}</span>
                </div>
                <p class="text-xs text-slate-600 mt-0.5">{{ xe.tenLaiXe }} · {{ xe.tenNhaThauVanTai }}</p>
              </div>
              <span :class="getStatusBadgeClass(xe.trangThai)" class="px-2.5 py-1 rounded-full text-xs font-bold whitespace-nowrap">
                {{ getStatusLabel(xe.trangThai) }}
              </span>
            </div>

            <div class="text-xs text-slate-600 space-y-1 bg-slate-50 rounded-lg p-2.5 border border-slate-100">
              <div class="flex justify-between">
                <span class="text-slate-400">Lý do:</span>
                <span class="font-semibold text-slate-700">{{ xe.lyDoVaoKho || '-' }}</span>
              </div>
              <div class="flex justify-between">
                <span class="text-slate-400">Giờ đăng ký:</span>
                <span class="font-medium">{{ formatDateTime(xe.gioDangKy) }}</span>
              </div>
              <div v-if="xe.shipments?.length" class="pt-1">
                <span class="text-slate-400">Shipment: </span>
                <span class="font-semibold text-blue-700">{{ xe.shipments.join(', ') }}</span>
              </div>
              <div v-if="xe.stOs?.length || xe.stos?.length" class="pt-0.5">
                <span class="text-slate-400">STO / TO: </span>
                <span class="font-semibold text-indigo-700">{{ (xe.stOs || xe.stos).join(', ') }}</span>
              </div>
            </div>

            <!-- Attachment summary -->
            <div class="flex flex-wrap items-center gap-1.5 text-xs">
              <span
                v-if="(xe.taiLieuDinhKems?.length || 0) === 0"
                class="px-2 py-0.5 rounded-full bg-slate-100 text-slate-500 font-medium"
              >
                Chưa đính kèm
              </span>
              <template v-else>
                <span v-if="xe.soFileNhanVien > 0" class="px-2 py-0.5 rounded-full bg-blue-100 text-blue-700 font-semibold">
                  Kho: {{ xe.soFileNhanVien }} file
                </span>
                <span v-if="xe.soFileLaiXe > 0" class="px-2 py-0.5 rounded-full bg-amber-100 text-amber-800 font-semibold">
                  Lái xe: {{ xe.soFileLaiXe }} file
                </span>
              </template>
            </div>

            <!-- Action Buttons -->
            <div class="flex items-center gap-2 pt-2 border-t border-slate-100">
              <button
                v-if="isMobileOrTablet"
                type="button"
                @click="triggerCameraForXe(xe)"
                :disabled="uploadingXeId === xe.id"
                class="inline-flex items-center justify-center gap-1.5 px-3 py-2 rounded-lg bg-blue-50 border border-blue-200 text-blue-700 hover:bg-blue-100 disabled:opacity-50 text-xs font-bold transition-colors"
                title="Chụp ảnh chứng từ bằng camera"
              >
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                  <path stroke-linecap="round" stroke-linejoin="round" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
                </svg>
                <span>Chụp ảnh</span>
              </button>

              <button
                type="button"
                @click="triggerFilePickerForXe(xe)"
                :disabled="uploadingXeId === xe.id"
                class="flex-1 inline-flex items-center justify-center gap-1.5 px-3 py-2 rounded-lg bg-white border border-slate-300 text-slate-700 hover:bg-blue-50 hover:border-blue-400 hover:text-blue-700 disabled:opacity-50 text-xs font-bold transition-colors"
              >
                <svg v-if="uploadingXeId === xe.id" class="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24">
                  <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
                  <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
                </svg>
                <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
                </svg>
                <span>{{ uploadingXeId === xe.id ? 'Đang tải...' : 'Đính kèm' }}</span>
              </button>

              <button
                type="button"
                @click="openViewModal(xe)"
                :disabled="!xe.taiLieuDinhKems || xe.taiLieuDinhKems.length === 0"
                class="inline-flex items-center justify-center gap-1.5 px-3.5 py-2 rounded-lg text-xs font-bold transition-colors"
                :class="xe.taiLieuDinhKems && xe.taiLieuDinhKems.length > 0
                  ? 'bg-emerald-600 text-white hover:bg-emerald-700 shadow-sm'
                  : 'bg-slate-100 text-slate-400 cursor-not-allowed border border-slate-200'"
              >
                <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                  <path stroke-linecap="round" stroke-linejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                </svg>
                <span>View{{ xe.taiLieuDinhKems?.length ? ` (${xe.taiLieuDinhKems.length})` : '' }}</span>
              </button>
            </div>
          </div>
        </div>

        <!-- Desktop Table View -->
        <div class="hidden lg:block bg-white rounded-xl border border-slate-200 shadow-sm overflow-hidden">
          <div class="overflow-x-auto">
            <table class="w-full text-left border-collapse">
              <thead>
                <tr class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-600 uppercase">
                  <th class="px-4 py-3 w-12 text-center">STT</th>
                  <th class="px-4 py-3 whitespace-nowrap">Biển số / Thẻ</th>
                  <th class="px-4 py-3 whitespace-nowrap">Lái xe / Nhà vận tải</th>
                  <th class="px-4 py-3 whitespace-nowrap">Thời gian / Lý do</th>
                  <th class="px-4 py-3">Số Shipment / STO</th>
                  <th class="px-4 py-3 whitespace-nowrap text-center">Trạng thái xe</th>
                  <th class="px-4 py-3 whitespace-nowrap text-center">Chứng từ</th>
                  <th class="px-4 py-3 whitespace-nowrap text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-100 text-sm">
                <tr
                  v-for="(xe, idx) in vehicles"
                  :key="'row-' + xe.id"
                  class="hover:bg-slate-50/80 transition-colors"
                >
                  <td class="px-4 py-3 text-center text-slate-400 font-semibold text-xs">{{ idx + 1 }}</td>
                  <td class="px-4 py-3 whitespace-nowrap">
                    <div class="font-bold text-slate-900">{{ xe.bienSo }}</div>
                    <div class="text-xs text-slate-500 font-mono">Thẻ: {{ xe.sothe }}</div>
                  </td>
                  <td class="px-4 py-3">
                    <div class="font-semibold text-slate-800">{{ xe.tenLaiXe }}</div>
                    <div class="text-xs text-slate-500">{{ xe.tenNhaThauVanTai }}</div>
                  </td>
                  <td class="px-4 py-3 whitespace-nowrap">
                    <div class="text-xs font-semibold text-slate-700">{{ xe.lyDoVaoKho || '-' }}</div>
                    <div class="text-xs text-slate-500 mt-0.5">ĐK: {{ formatDateTime(xe.gioDangKy) }}</div>
                  </td>
                  <td class="px-4 py-3">
                    <div class="flex flex-col gap-1 text-xs">
                      <div v-if="xe.shipments?.length" class="flex flex-wrap gap-1">
                        <span
                          v-for="(s, sIdx) in xe.shipments"
                          :key="'sh-' + sIdx"
                          class="px-2 py-0.5 rounded bg-blue-50 text-blue-700 border border-blue-100 font-medium"
                        >
                          SM: {{ s }}
                        </span>
                      </div>
                      <div v-if="(xe.stOs || xe.stos)?.length" class="flex flex-wrap gap-1">
                        <span
                          v-for="(sto, stoIdx) in (xe.stOs || xe.stos)"
                          :key="'sto-' + stoIdx"
                          class="px-2 py-0.5 rounded bg-indigo-50 text-indigo-700 border border-indigo-100 font-medium"
                        >
                          STO: {{ sto }}
                        </span>
                      </div>
                      <span v-if="!xe.shipments?.length && !(xe.stOs || xe.stos)?.length" class="text-slate-400">-</span>
                    </div>
                  </td>
                  <td class="px-4 py-3 text-center whitespace-nowrap">
                    <span :class="getStatusBadgeClass(xe.trangThai)" class="px-2.5 py-1 rounded-full text-xs font-bold">
                      {{ getStatusLabel(xe.trangThai) }}
                    </span>
                  </td>
                  <td class="px-4 py-3 text-center whitespace-nowrap">
                    <div v-if="(xe.taiLieuDinhKems?.length || 0) === 0">
                      <span class="px-2.5 py-1 rounded-full bg-slate-100 text-slate-500 text-xs font-medium">
                        Chưa đính kèm
                      </span>
                    </div>
                    <div v-else class="flex flex-col items-center gap-1">
                      <span v-if="xe.soFileNhanVien > 0" class="px-2 py-0.5 rounded-full bg-blue-100 text-blue-700 text-xs font-bold">
                        Kho: {{ xe.soFileNhanVien }}
                      </span>
                      <span v-if="xe.soFileLaiXe > 0" class="px-2 py-0.5 rounded-full bg-amber-100 text-amber-800 text-xs font-bold">
                        Lái xe: {{ xe.soFileLaiXe }}
                      </span>
                    </div>
                  </td>
                  <td class="px-4 py-3 text-right whitespace-nowrap">
                    <div class="inline-flex items-center justify-end gap-1.5">
                      <button
                        v-if="isMobileOrTablet"
                        type="button"
                        @click="triggerCameraForXe(xe)"
                        :disabled="uploadingXeId === xe.id"
                        class="inline-flex items-center justify-center p-2 rounded-lg bg-blue-50 border border-blue-200 text-blue-700 hover:bg-blue-100 disabled:opacity-50 transition-colors"
                        title="Chụp ảnh chứng từ"
                      >
                        <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <path stroke-linecap="round" stroke-linejoin="round" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                          <path stroke-linecap="round" stroke-linejoin="round" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
                        </svg>
                      </button>

                      <button
                        type="button"
                        @click="triggerFilePickerForXe(xe)"
                        :disabled="uploadingXeId === xe.id"
                        class="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-white border border-slate-300 text-slate-700 hover:bg-blue-50 hover:border-blue-400 hover:text-blue-700 disabled:opacity-50 text-xs font-bold transition-colors"
                        title="Đính kèm ảnh hoặc file PDF"
                      >
                        <svg v-if="uploadingXeId === xe.id" class="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24">
                          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
                          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
                        </svg>
                        <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <path stroke-linecap="round" stroke-linejoin="round" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
                        </svg>
                        <span>{{ uploadingXeId === xe.id ? 'Đang tải...' : 'Đính kèm' }}</span>
                      </button>

                      <button
                        type="button"
                        @click="openViewModal(xe)"
                        :disabled="!xe.taiLieuDinhKems || xe.taiLieuDinhKems.length === 0"
                        class="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-bold transition-colors"
                        :class="xe.taiLieuDinhKems && xe.taiLieuDinhKems.length > 0
                          ? 'bg-emerald-600 text-white hover:bg-emerald-700 shadow-sm'
                          : 'bg-slate-100 text-slate-400 cursor-not-allowed border border-slate-200'"
                        :title="xe.taiLieuDinhKems?.length ? 'Xem danh sách tài liệu đính kèm' : 'Chưa có tài liệu đính kèm'"
                      >
                        <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <path stroke-linecap="round" stroke-linejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                          <path stroke-linecap="round" stroke-linejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                        </svg>
                        <span>View{{ xe.taiLieuDinhKems?.length ? ` (${xe.taiLieuDinhKems.length})` : '' }}</span>
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </template>
    </div>

    <!-- Modal Nhập nhiều số Shipment / STO -->
    <div
      v-if="multiInputModal.open"
      @click.self="multiInputModal.open = false"
      class="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4"
    >
      <div class="bg-white rounded-2xl shadow-2xl w-full max-w-lg overflow-hidden">
        <div class="px-5 py-4 border-b border-slate-200 bg-slate-50 flex items-center justify-between">
          <div>
            <h3 class="text-base font-bold text-slate-800">
              {{ multiInputModal.type === 'shipment' ? 'Nhập nhiều số Shipment' : 'Nhập nhiều số STO' }}
            </h3>
            <p class="text-xs text-slate-500 mt-0.5">
              Dán danh sách mã, mỗi mã cách nhau bởi dấu phẩy (,), dấu chấm phẩy (;) hoặc xuống dòng
            </p>
          </div>
          <button
            type="button"
            @click="multiInputModal.open = false"
            class="p-1.5 rounded-lg text-slate-400 hover:text-slate-700 hover:bg-slate-200"
          >
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>

        <div class="p-5 space-y-3">
          <textarea
            v-model="multiInputModal.text"
            rows="6"
            class="w-full px-3 py-2.5 border border-slate-300 rounded-xl text-sm font-mono focus:outline-none focus:ring-2 focus:ring-blue-500"
            :placeholder="multiInputModal.type === 'shipment' ? 'Ví dụ:\n231321; 1321231; 998877\nhoặc 231321, 1321231' : 'Ví dụ:\n213131; 456789\nhoặc 213131, 456789'"
          ></textarea>
          <div class="flex items-center justify-between text-xs text-slate-500">
            <span>Đã nhận diện: <strong class="text-blue-700">{{ parsedMultiModalTokens.length }}</strong> mã</span>
            <button
              v-if="multiInputModal.text"
              type="button"
              @click="multiInputModal.text = ''"
              class="text-red-600 hover:underline font-semibold"
            >
              Xóa hết
            </button>
          </div>
        </div>

        <div class="px-5 py-3 border-t border-slate-200 bg-slate-50 flex justify-end gap-2">
          <button
            type="button"
            @click="multiInputModal.open = false"
            class="px-4 py-2 rounded-lg bg-white border border-slate-300 text-slate-700 hover:bg-slate-100 text-sm font-semibold"
          >
            Hủy
          </button>
          <button
            type="button"
            @click="applyMultiInputModal"
            class="px-4 py-2 rounded-lg bg-blue-600 text-white hover:bg-blue-700 text-sm font-bold shadow-sm"
          >
            Áp dụng
          </button>
        </div>
      </div>
    </div>

    <!-- Modal View danh sách file đã đính kèm -->
    <div
      v-if="viewingXe"
      @click.self="closeViewModal"
      class="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center z-50 p-4"
    >
      <div class="bg-white rounded-2xl shadow-2xl w-full max-w-2xl max-h-[85vh] flex flex-col overflow-hidden">
        <!-- Modal Header -->
        <div class="px-5 py-4 border-b border-slate-200 bg-slate-50 flex items-center justify-between gap-3">
          <div class="min-w-0">
            <h3 class="text-lg font-bold text-slate-800 truncate">
              Tài liệu đính kèm — {{ viewingXe.bienSo }}
            </h3>
            <p class="text-xs text-slate-500 mt-0.5 truncate">
              {{ viewingXe.tenLaiXe }} · Thẻ: {{ viewingXe.sothe }} · {{ viewingXe.lyDoVaoKho }}
            </p>
          </div>
          <div class="flex items-center gap-2 shrink-0">
            <button
              v-if="isMobileOrTablet"
              type="button"
              @click="triggerCameraForXe(viewingXe)"
              :disabled="uploadingXeId === viewingXe.id"
              class="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-lg bg-blue-50 border border-blue-200 text-blue-700 hover:bg-blue-100 text-xs font-bold"
              title="Chụp ảnh thêm"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path stroke-linecap="round" stroke-linejoin="round" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                <path stroke-linecap="round" stroke-linejoin="round" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
              </svg>
            </button>
            <button
              type="button"
              @click="triggerFilePickerForXe(viewingXe)"
              :disabled="uploadingXeId === viewingXe.id"
              class="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-lg bg-blue-600 text-white hover:bg-blue-700 text-xs font-bold"
            >
              <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path stroke-linecap="round" stroke-linejoin="round" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
              </svg>
              <span>Thêm file</span>
            </button>
            <button
              type="button"
              @click="closeViewModal"
              class="p-1.5 rounded-lg text-slate-400 hover:text-slate-700 hover:bg-slate-200 transition-colors"
            >
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>

        <!-- Modal Body -->
        <div class="flex-1 overflow-y-auto p-5 space-y-3">
          <div v-if="!viewingXe.taiLieuDinhKems || viewingXe.taiLieuDinhKems.length === 0" class="py-10 text-center text-slate-400 text-sm">
            Chưa có tài liệu đính kèm nào.
          </div>

          <div
            v-for="file in viewingXe.taiLieuDinhKems"
            :key="file.id"
            class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 p-3.5 rounded-xl border border-slate-200 bg-white hover:border-blue-200 transition-colors"
          >
            <div class="flex items-start gap-3 min-w-0">
              <!-- Thumbnail / PDF icon -->
              <button
                v-if="isImageFile(file)"
                type="button"
                @click="openPreviewFile(file)"
                class="w-12 h-12 rounded-lg overflow-hidden border border-slate-200 shrink-0 bg-slate-100 hover:ring-2 hover:ring-blue-500 transition-all"
                title="Xem ảnh"
              >
                <img :src="getFileUrl(file.id, false)" :alt="file.tenFile" class="w-full h-full object-cover" loading="lazy" />
              </button>
              <a
                v-else
                :href="getFileUrl(file.id, false)"
                target="_blank"
                rel="noopener"
                class="w-12 h-12 rounded-lg bg-red-50 border border-red-200 text-red-600 flex items-center justify-center shrink-0 text-xs font-bold hover:bg-red-100"
                title="Mở file PDF"
              >
                PDF
              </a>

              <div class="min-w-0 flex-1">
                <div class="flex flex-wrap items-center gap-1.5">
                  <p class="text-sm font-bold text-slate-800 truncate max-w-[260px]" :title="file.tenFile">{{ file.tenFile }}</p>
                  <span
                    :class="file.loaiNguoiDinhKem === 'NhanVien'
                      ? 'bg-blue-100 text-blue-700 border-blue-200'
                      : 'bg-amber-100 text-amber-800 border-amber-200'"
                    class="px-2 py-0.5 rounded-full text-[11px] font-bold border"
                  >
                    {{ file.loaiNguoiDinhKem === 'NhanVien' ? 'Nhân viên kho' : 'Lái xe' }}
                  </span>
                </div>
                <div class="text-xs text-slate-500 mt-1 flex flex-wrap gap-x-3 gap-y-0.5">
                  <span>Người lưu: <strong class="text-slate-700">{{ file.userDinhKem || '-' }}</strong></span>
                  <span>Giờ lưu: <strong class="text-slate-700">{{ formatDateTime(file.gioDinhKem) }}</strong></span>
                  <span>{{ formatSize(file.kichThuoc) }}</span>
                </div>
                <div v-if="file.soChungTu || file.loaiChungTu" class="text-xs text-slate-500 mt-0.5">
                  Chứng từ: <span class="font-semibold text-slate-700">{{ [file.loaiChungTu, file.soChungTu].filter(Boolean).join(' - ') }}</span>
                </div>
              </div>
            </div>

            <div class="flex items-center gap-2 shrink-0 self-end sm:self-center">
              <button
                v-if="isImageFile(file)"
                type="button"
                @click="openPreviewFile(file)"
                class="px-3 py-1.5 rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-bold transition-colors"
              >
                Xem
              </button>
              <a
                v-else
                :href="getFileUrl(file.id, false)"
                target="_blank"
                rel="noopener"
                class="px-3 py-1.5 rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-bold transition-colors"
              >
                Xem
              </a>

              <a
                :href="getFileUrl(file.id, true)"
                :download="file.tenFile"
                class="inline-flex items-center gap-1 px-3 py-1.5 rounded-lg bg-blue-600 hover:bg-blue-700 text-white text-xs font-bold transition-colors"
              >
                <svg class="w-3.5 h-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
                </svg>
                <span>Tải về</span>
              </a>
            </div>
          </div>
        </div>

        <!-- Modal Footer -->
        <div class="px-5 py-3 border-t border-slate-200 bg-slate-50 flex justify-end">
          <button
            type="button"
            @click="closeViewModal"
            class="px-4 py-2 rounded-lg bg-slate-800 text-white hover:bg-slate-900 text-sm font-semibold"
          >
            Đóng
          </button>
        </div>
      </div>
    </div>

    <!-- Image Preview Lightbox -->
    <div
      v-if="previewFile"
      @click.self="previewFile = null"
      class="fixed inset-0 bg-black/80 backdrop-blur-sm flex items-center justify-center z-[60] p-4"
    >
      <div class="relative max-w-4xl w-full bg-white rounded-2xl overflow-hidden shadow-2xl">
        <div class="flex items-center justify-between px-4 py-3 border-b border-slate-200">
          <p class="text-sm font-semibold text-slate-700 truncate pr-4">{{ previewFile.tenFile }}</p>
          <div class="flex items-center gap-2">
            <a
              :href="getFileUrl(previewFile.id, true)"
              :download="previewFile.tenFile"
              class="px-3 py-1 rounded-lg bg-blue-600 text-white hover:bg-blue-700 text-xs font-bold"
            >
              Tải về
            </a>
            <button
              type="button"
              @click="previewFile = null"
              class="p-1.5 rounded-lg text-slate-500 hover:bg-slate-100 hover:text-slate-800"
            >
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>
        <div class="p-3 bg-slate-900 flex items-center justify-center max-h-[82vh] overflow-auto">
          <img :src="getFileUrl(previewFile.id, false)" :alt="previewFile.tenFile" class="max-h-[76vh] max-w-full object-contain rounded" />
        </div>
      </div>
    </div>

    <!-- Toast Notification -->
    <div
      v-if="toast.show"
      :class="toast.type === 'error' ? 'bg-red-600' : 'bg-emerald-600'"
      class="fixed bottom-5 right-5 z-[70] text-white px-4 py-3 rounded-xl shadow-lg text-sm font-semibold flex items-center gap-2 max-w-sm"
    >
      <span>{{ toast.message }}</span>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onBeforeUnmount } from 'vue'
import { useRuntimeConfig } from '#app'

const props = defineProps({
  khohangId: {
    type: [Number, String, null],
    default: null
  },
  khohangName: {
    type: String,
    default: ''
  },
  nhanvienInfo: {
    type: Object,
    default: null
  }
})

const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl

const getTodayStr = () => {
  const now = new Date()
  const y = now.getFullYear()
  const m = String(now.getMonth() + 1).padStart(2, '0')
  const d = String(now.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

// Filters (all default to "all")
const selectedTrangThai = ref('all')
const dateMode = ref('single')
const singleDate = ref(getTodayStr())
const fromDate = ref(getTodayStr())
const toDate = ref(getTodayStr())
const bienSoInput = ref('')
const soShipmentInput = ref('')
const soSTOInput = ref('')
const selectedTrangThaiChungTu = ref('all')

const isInitialInYardView = ref(true)
const loading = ref(false)
const downloading = ref(false)
const vehicles = ref([])

// Multi-code paste modal (>>)
const multiInputModal = ref({
  open: false,
  type: 'shipment',
  text: ''
})

const parseCodeTokens = (raw) => {
  if (!raw) return []
  const seen = new Set()
  const out = []
  for (const part of String(raw).split(/[,;\r\n]+/)) {
    const t = part.trim()
    if (t && !seen.has(t.toLowerCase())) {
      seen.add(t.toLowerCase())
      out.push(t)
    }
  }
  return out
}

const shipmentCount = computed(() => parseCodeTokens(soShipmentInput.value).length)
const stoCount = computed(() => parseCodeTokens(soSTOInput.value).length)
const parsedMultiModalTokens = computed(() => parseCodeTokens(multiInputModal.value.text))

const openMultiInputModal = (type) => {
  multiInputModal.value.type = type
  const current = type === 'shipment' ? soShipmentInput.value : soSTOInput.value
  multiInputModal.value.text = parseCodeTokens(current).join('; ')
  multiInputModal.value.open = true
}

const applyMultiInputModal = () => {
  const joined = parsedMultiModalTokens.value.join('; ')
  if (multiInputModal.value.type === 'shipment') {
    soShipmentInput.value = joined
  } else {
    soSTOInput.value = joined
  }
  multiInputModal.value.open = false
}

// Device detection (mobile/tablet vs desktop)
const isMobileOrTablet = ref(false)
const detectMobileOrTablet = () => {
  if (typeof window === 'undefined') return false
  const ua = navigator.userAgent || ''
  const isTouchDevice = navigator.maxTouchPoints > 0 || 'ontouchstart' in window
  const isCoarsePointer = window.matchMedia?.('(pointer: coarse)').matches || false
  const isMobileUA = /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini|Tablet/i.test(ua)
  const isIpadOS = /Macintosh/i.test(ua) && navigator.maxTouchPoints > 1
  const isSmallOrTabletViewport = window.innerWidth <= 1024
  return isMobileUA || isIpadOS || isCoarsePointer || (isTouchDevice && isSmallOrTabletViewport) || isSmallOrTabletViewport
}
const updateDeviceMode = () => {
  isMobileOrTablet.value = detectMobileOrTablet()
}

// Upload state
const cameraInputRef = ref(null)
const fileInputRef = ref(null)
const activeAttachXe = ref(null)
const uploadingXeId = ref(null)

// View modal & preview
const viewingXe = ref(null)
const previewFile = ref(null)

// Toast
const toast = ref({ show: false, message: '', type: 'success' })
let toastTimer = null
const showToast = (message, type = 'success') => {
  toast.value = { show: true, message, type }
  if (toastTimer) clearTimeout(toastTimer)
  toastTimer = setTimeout(() => {
    toast.value.show = false
  }, 3500)
}

const MAX_FILE_SIZE = 20 * 1024 * 1024 // 20 MB
const ALLOWED_EXTS = ['.jpg', '.jpeg', '.png', '.gif', '.webp', '.bmp', '.heic', '.heif', '.pdf']

const fetchVehicles = async (onlyInYard = false) => {
  if (!props.khohangId) return
  loading.value = true
  try {
    const params = new URLSearchParams()
    params.append('khohangId', String(props.khohangId))

    if (onlyInYard) {
      params.append('onlyInYard', 'true')
    } else {
      params.append('trangThai', selectedTrangThai.value)
      if (dateMode.value === 'single' && singleDate.value) {
        params.append('fromDate', singleDate.value)
        params.append('toDate', singleDate.value)
      } else if (dateMode.value === 'range') {
        if (fromDate.value) params.append('fromDate', fromDate.value)
        if (toDate.value) params.append('toDate', toDate.value)
      }
      if (bienSoInput.value.trim()) params.append('bienSo', bienSoInput.value.trim())
      if (soShipmentInput.value.trim()) params.append('soShipment', soShipmentInput.value.trim())
      if (soSTOInput.value.trim()) params.append('soSTO', soSTOInput.value.trim())
      params.append('trangThaiChungTu', selectedTrangThaiChungTu.value)
    }

    const res = await $fetch(`${apiBase}/Danhsachxetrongkho/scan-chungtu?${params.toString()}`)
    vehicles.value = Array.isArray(res) ? res : []

    // Keep viewing modal in sync if open
    if (viewingXe.value) {
      const updated = vehicles.value.find(v => v.id === viewingXe.value.id)
      if (updated) viewingXe.value = updated
    }
  } catch (err) {
    console.error('Lỗi tải danh sách scan chứng từ:', err)
    showToast(err.response?._data?.message || 'Không thể tải danh sách chuyến xe.', 'error')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  isInitialInYardView.value = false
  fetchVehicles(false)
}

const resetToInYard = () => {
  isInitialInYardView.value = true
  selectedTrangThai.value = 'all'
  bienSoInput.value = ''
  soShipmentInput.value = ''
  soSTOInput.value = ''
  selectedTrangThaiChungTu.value = 'all'
  fetchVehicles(true)
}

const triggerCameraForXe = (xe) => {
  activeAttachXe.value = xe
  cameraInputRef.value?.click()
}

const triggerFilePickerForXe = (xe) => {
  activeAttachXe.value = xe
  fileInputRef.value?.click()
}

const getStaffUserLabel = () => {
  const nv = props.nhanvienInfo
  if (!nv) return 'Nhân viên kho'
  const name = nv.tnv || nv.ten || nv.username || ''
  const code = nv.mnv || nv.maNv || ''
  if (name && code) return `${name} (${code})`
  return name || code || 'Nhân viên kho'
}

const buildRowSoChungTu = (xe) => {
  const parts = []
  if (xe.shipments?.length) parts.push(...xe.shipments)
  const stos = xe.stOs || xe.stos || []
  if (stos.length) parts.push(...stos)
  return parts.join(', ').slice(0, 200)
}

const onFilesSelected = async (event) => {
  const input = event.target
  const selectedFiles = input?.files ? Array.from(input.files) : []
  if (input) input.value = ''

  const xe = activeAttachXe.value
  if (!xe || selectedFiles.length === 0) return

  const validFiles = []
  const errors = []
  for (const file of selectedFiles) {
    const ext = file.name.includes('.') ? '.' + file.name.split('.').pop().toLowerCase() : ''
    const isImage = file.type.startsWith('image/') || ['.jpg', '.jpeg', '.png', '.gif', '.webp', '.bmp', '.heic', '.heif'].includes(ext)
    const isPdf = file.type === 'application/pdf' || ext === '.pdf'
    if (!isImage && !isPdf && !ALLOWED_EXTS.includes(ext)) {
      errors.push(`"${file.name}" không phải tệp ảnh hoặc PDF.`)
      continue
    }
    if (file.size > MAX_FILE_SIZE) {
      errors.push(`"${file.name}" vượt quá giới hạn 20MB.`)
      continue
    }
    validFiles.push(file)
  }

  if (errors.length > 0) {
    showToast(errors[0], 'error')
  }
  if (validFiles.length === 0) return

  uploadingXeId.value = xe.id
  try {
    const formData = new FormData()
    formData.append('danhsachxetrongkhoId', xe.id)
    formData.append('loaiChungTu', xe.lyDoVaoKho || 'Chứng từ kho')
    formData.append('soChungTu', buildRowSoChungTu(xe))
    formData.append('userDinhKem', getStaffUserLabel())
    formData.append('loaiNguoiDinhKem', 'NhanVien')
    for (const file of validFiles) {
      formData.append('files', file)
    }

    const res = await $fetch(`${apiBase}/TaiLieuDinhKems/upload`, {
      method: 'POST',
      body: formData
    })

    // Refresh attachments for this vehicle immediately
    const updatedAttachments = await $fetch(`${apiBase}/TaiLieuDinhKems/by-xe/${xe.id}`)
    const list = Array.isArray(updatedAttachments) ? updatedAttachments : []
    xe.taiLieuDinhKems = list
    xe.soFileNhanVien = list.filter(a => a.loaiNguoiDinhKem === 'NhanVien').length
    xe.soFileLaiXe = list.filter(a => a.loaiNguoiDinhKem !== 'NhanVien').length

    if (viewingXe.value && viewingXe.value.id === xe.id) {
      viewingXe.value = { ...xe }
    }

    showToast(res?.message || `Đã đính kèm ${validFiles.length} tài liệu thành công.`, 'success')
  } catch (err) {
    console.error('Lỗi tải lên tài liệu:', err)
    showToast(err.response?._data?.message || 'Có lỗi xảy ra khi đính kèm tài liệu.', 'error')
  } finally {
    uploadingXeId.value = null
  }
}

const openViewModal = (xe) => {
  if (!xe.taiLieuDinhKems || xe.taiLieuDinhKems.length === 0) return
  viewingXe.value = xe
}

const closeViewModal = () => {
  viewingXe.value = null
}

const openPreviewFile = (file) => {
  previewFile.value = file
}

const isImageFile = (file) => {
  if (!file) return false
  if (file.contentType?.toLowerCase().startsWith('image/')) return true
  const name = (file.tenFile || '').toLowerCase()
  return /\.(jpg|jpeg|png|gif|webp|bmp|heic|heif)$/.test(name)
}

const getFileUrl = (id, download = false) => {
  return `${apiBase}/TaiLieuDinhKems/${id}/file${download ? '?download=true' : ''}`
}

const getStatusLabel = (trangThai) => {
  if (trangThai === 0) return 'Đã đăng ký'
  if (trangThai === 1) return 'Trong sân'
  if (trangThai === 2) return 'Chuẩn bị ra sân'
  if (trangThai === 3) return 'Đã hoàn thành'
  return 'Khác'
}

const getStatusBadgeClass = (trangThai) => {
  if (trangThai === 1) return 'bg-blue-100 text-blue-700'
  if (trangThai === 2) return 'bg-amber-100 text-amber-800'
  if (trangThai === 3) return 'bg-emerald-100 text-emerald-700'
  return 'bg-slate-100 text-slate-600'
}

const formatDateTime = (val) => {
  if (!val) return '-'
  const d = new Date(val)
  if (Number.isNaN(d.getTime())) return String(val)
  const dd = String(d.getDate()).padStart(2, '0')
  const mm = String(d.getMonth() + 1).padStart(2, '0')
  const yyyy = d.getFullYear()
  const hh = String(d.getHours()).padStart(2, '0')
  const min = String(d.getMinutes()).padStart(2, '0')
  return `${dd}/${mm}/${yyyy} ${hh}:${min}`
}

const formatSize = (bytes) => {
  if (!bytes || bytes < 1024) return `${bytes || 0} B`
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`
}

const sanitizeFilePart = (str) => {
  return String(str || '')
    .replace(/[\\/:*?"<>|]+/g, '_')
    .replace(/\s+/g, '_')
    .replace(/_+/g, '_')
    .replace(/^_+|_+$/g, '')
}

const getFileExt = (file) => {
  const name = file?.tenFile || ''
  const dotIdx = name.lastIndexOf('.')
  if (dotIdx > 0 && dotIdx < name.length - 1) {
    return name.slice(dotIdx).toLowerCase()
  }
  const ct = (file?.contentType || '').toLowerCase()
  if (ct === 'application/pdf') return '.pdf'
  if (ct === 'image/png') return '.png'
  if (ct === 'image/webp') return '.webp'
  return '.jpg'
}

const buildRowAttachmentLabel = (stt, xe) => {
  const stos = (xe.stOs || xe.stos || []).map(s => sanitizeFilePart(s)).filter(Boolean)
  const sms = (xe.shipments || []).map(s => sanitizeFilePart(s)).filter(Boolean)

  const parts = []
  if (stos.length > 0) parts.push(`STO_${stos.join('_')}`)
  if (sms.length > 0) parts.push(`SM_${sms.join('_')}`)

  let base = parts.length > 0
    ? `${stt}-${parts.join('-')}`
    : `${stt}-${sanitizeFilePart(xe.bienSo || 'Xe')}`

  if (base.length > 130) {
    base = base.slice(0, 130).replace(/_+$/, '')
  }
  return base
}

const downloadScanPackage = async () => {
  if (vehicles.value.length === 0 || downloading.value) return
  downloading.value = true
  try {
    const excelModule = await import('exceljs')
    const ExcelJS = excelModule.default || excelModule
    const workbook = new ExcelJS.Workbook()
    const sheet = workbook.addWorksheet('Danh sách Scan chứng từ')

    sheet.columns = [
      { header: 'STT', key: 'stt', width: 7 },
      { header: 'Biển số', key: 'bienSo', width: 15 },
      { header: 'Số thẻ', key: 'sothe', width: 12 },
      { header: 'Lái xe', key: 'tenLaiXe', width: 22 },
      { header: 'Nhà vận tải', key: 'tenNhaThauVanTai', width: 22 },
      { header: 'Lý do vào kho', key: 'lyDoVaoKho', width: 18 },
      { header: 'Giờ đăng ký', key: 'gioDangKy', width: 18 },
      { header: 'Số Shipment', key: 'shipments', width: 24 },
      { header: 'Số STO', key: 'stos', width: 24 },
      { header: 'Trạng thái xe', key: 'trangThai', width: 16 },
      { header: 'File Kho', key: 'soFileNhanVien', width: 11 },
      { header: 'File Lái xe', key: 'soFileLaiXe', width: 11 },
      { header: 'Tổng file', key: 'tongFile', width: 11 },
      { header: 'Tên file đính kèm trong thư mục', key: 'fileNames', width: 42 }
    ]

    const headerRow = sheet.getRow(1)
    headerRow.font = { bold: true, color: { argb: 'FFFFFFFF' } }
    headerRow.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FF1D4ED8' } }
    headerRow.alignment = { vertical: 'middle', horizontal: 'center', wrapText: true }
    headerRow.height = 26

    const zipEntries = []

    vehicles.value.forEach((xe, idx) => {
      const stt = idx + 1
      const stos = xe.stOs || xe.stos || []
      const sms = xe.shipments || []
      const atts = xe.taiLieuDinhKems || []
      const baseLabel = buildRowAttachmentLabel(stt, xe)

      const savedNames = []
      atts.forEach((att, fIdx) => {
        const ext = getFileExt(att)
        const suffix = atts.length > 1 ? `_${fIdx + 1}` : ''
        const fileName = `${baseLabel}${suffix}${ext}`
        savedNames.push(fileName)
        zipEntries.push({
          id: att.id,
          entryPath: `FileDinhKem/${fileName}`
        })
      })

      const row = sheet.addRow({
        stt,
        bienSo: xe.bienSo || '',
        sothe: xe.sothe || '',
        tenLaiXe: xe.tenLaiXe || '',
        tenNhaThauVanTai: xe.tenNhaThauVanTai || '',
        lyDoVaoKho: xe.lyDoVaoKho || '',
        gioDangKy: formatDateTime(xe.gioDangKy),
        shipments: sms.join('; '),
        stos: stos.join('; '),
        trangThai: getStatusLabel(xe.trangThai),
        soFileNhanVien: xe.soFileNhanVien || 0,
        soFileLaiXe: xe.soFileLaiXe || 0,
        tongFile: atts.length,
        fileNames: savedNames.join('; ')
      })

      row.alignment = { vertical: 'middle', wrapText: true }
      row.getCell('stt').alignment = { vertical: 'middle', horizontal: 'center' }
      row.getCell('soFileNhanVien').alignment = { vertical: 'middle', horizontal: 'center' }
      row.getCell('soFileLaiXe').alignment = { vertical: 'middle', horizontal: 'center' }
      row.getCell('tongFile').alignment = { vertical: 'middle', horizontal: 'center' }
    })

    sheet.eachRow((row) => {
      row.eachCell((cell) => {
        cell.border = {
          top: { style: 'thin', color: { argb: 'FFE2E8F0' } },
          left: { style: 'thin', color: { argb: 'FFE2E8F0' } },
          bottom: { style: 'thin', color: { argb: 'FFE2E8F0' } },
          right: { style: 'thin', color: { argb: 'FFE2E8F0' } }
        }
      })
    })

    const buffer = await workbook.xlsx.writeBuffer()
    const now = new Date()
    const stamp = `${now.getFullYear()}${String(now.getMonth() + 1).padStart(2, '0')}${String(now.getDate()).padStart(2, '0')}_${String(now.getHours()).padStart(2, '0')}${String(now.getMinutes()).padStart(2, '0')}`
    const khoPart = sanitizeFilePart(props.khohangName || 'Kho')
    const excelFileName = `DanhSach_ScanChungTu_${khoPart}_${stamp}.xlsx`
    const zipFileName = `ScanChungTu_${khoPart}_${stamp}.zip`

    const excelBlob = new Blob([buffer], {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
    })

    const formData = new FormData()
    formData.append('excelFile', excelBlob, excelFileName)
    formData.append('entriesJson', JSON.stringify(zipEntries))
    formData.append('zipFileName', zipFileName)

    const response = await fetch(`${apiBase}/Danhsachxetrongkho/download-scan-zip`, {
      method: 'POST',
      body: formData
    })

    if (!response.ok) {
      throw new Error('Không thể tạo file tải xuống.')
    }

    const zipBlob = await response.blob()
    const url = URL.createObjectURL(zipBlob)
    const a = document.createElement('a')
    a.href = url
    a.download = zipFileName
    document.body.appendChild(a)
    a.click()
    document.body.removeChild(a)
    URL.revokeObjectURL(url)

    showToast(`Đã tải xuống ${zipFileName} (${zipEntries.length} file đính kèm + file Excel).`, 'success')
  } catch (err) {
    console.error('Lỗi download file scan:', err)
    showToast(err?.message || 'Có lỗi xảy ra khi tải xuống file scan.', 'error')
  } finally {
    downloading.value = false
  }
}

watch(
  () => props.khohangId,
  (newId) => {
    if (newId) {
      fetchVehicles(isInitialInYardView.value)
    }
  }
)

onMounted(() => {
  if (process.client) {
    updateDeviceMode()
    window.addEventListener('resize', updateDeviceMode)
  }
  if (props.khohangId) {
    fetchVehicles(true)
  }
})

onBeforeUnmount(() => {
  if (process.client) {
    window.removeEventListener('resize', updateDeviceMode)
  }
  if (toastTimer) clearTimeout(toastTimer)
})
</script>
