<template>
  <div class="flex flex-col h-full overflow-hidden bg-white">
    <!-- Top Header -->
    <div class="px-6 py-4 border-b border-slate-200 bg-slate-50 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3 shrink-0">
      <div class="flex items-center gap-3">
        <button @click="$emit('close')" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors" title="Quay lại danh mục báo cáo">
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18" /></svg>
        </button>
        <div>
          <h2 class="text-xl font-bold text-slate-800">Báo cáo nhập xuất hàng</h2>
          <p class="text-xs sm:text-sm text-slate-500 mt-0.5">
            Tổng hợp dữ liệu nhập xuất từ phát sinh sản phẩm theo phân loại chứng từ
          </p>
        </div>
      </div>

      <div class="flex items-center gap-2">
        <button
          @click="exportExcel"
          :disabled="!hasExecuted || reportRows.length === 0 || exporting"
          class="px-4 py-2 bg-emerald-600 text-white hover:bg-emerald-700 disabled:opacity-40 disabled:cursor-not-allowed transition-colors rounded-lg shadow-sm flex items-center gap-2 text-sm font-semibold"
        >
          <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" /></svg>
          {{ exporting ? 'Đang kết xuất...' : 'Kết xuất Excel' }}
        </button>
      </div>
    </div>

    <!-- Filter Panel -->
    <div class="px-6 py-4 border-b border-slate-200 bg-white shrink-0">
      <div class="flex flex-wrap items-end gap-3">
        <!-- Loại báo cáo -->
        <div class="w-full sm:w-48">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Loại báo cáo</label>
          <select
            v-model="selectedReportType"
            class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm bg-white font-medium text-slate-700 focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option v-for="rt in reportTypes" :key="rt.value" :value="rt.value">
              {{ rt.label }}
            </option>
          </select>
        </div>

        <!-- Date Mode & Pickers -->
        <div class="w-full sm:w-auto sm:min-w-[280px] flex-1 max-w-md">
          <div class="flex items-center justify-between gap-2 mb-1">
            <label class="text-xs font-semibold text-slate-600 uppercase">Thời gian</label>
            <div class="inline-flex rounded-md border border-slate-200 bg-slate-50 p-0.5 text-[11px]">
              <button
                @click="dateMode = 'single'"
                :class="dateMode === 'single' ? 'bg-white text-blue-600 font-bold shadow-sm' : 'text-slate-500 hover:text-slate-700'"
                class="px-2 py-0.5 rounded transition-colors"
              >
                Theo ngày
              </button>
              <button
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

        <!-- Số xe -->
        <div class="w-full sm:w-36">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Số xe</label>
          <div class="relative">
            <input
              v-model="soXeInput"
              list="baocao-soxe-list"
              type="text"
              placeholder="Tất cả"
              class="w-full px-3 py-2 pr-7 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 uppercase placeholder:normal-case"
            />
            <button
              v-if="soXeInput"
              @click="soXeInput = ''"
              class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600"
              title="Chọn tất cả"
            >
              <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
            </button>
            <datalist id="baocao-soxe-list">
              <option v-for="xe in filterOptions.soXes" :key="xe" :value="xe" />
            </datalist>
          </div>
        </div>

        <!-- Kho hàng (Modal Multi-Select) -->
        <div class="w-full sm:w-40">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Kho hàng</label>
          <button
            @click="openKhoModal"
            type="button"
            class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm bg-white hover:bg-slate-50 flex items-center justify-between gap-2 text-left transition-colors"
          >
            <span class="truncate font-medium" :class="selectedKhoIds.length === 0 ? 'text-slate-600' : 'text-blue-700'">
              {{ khoSelectionLabel }}
            </span>
            <svg class="w-4 h-4 text-slate-400 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" /></svg>
          </button>
        </div>

        <!-- Mã sản phẩm (Modal Multi-Select) -->
        <div class="w-full sm:w-44">
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-1">Mã sản phẩm</label>
          <button
            @click="openProductModal"
            type="button"
            class="w-full px-3 py-2 border border-slate-300 rounded-lg text-sm bg-white hover:bg-slate-50 flex items-center justify-between gap-2 text-left transition-colors"
          >
            <span class="truncate font-medium" :class="selectedProductCodes.length === 0 ? 'text-slate-600' : 'text-blue-700'">
              {{ productSelectionLabel }}
            </span>
            <svg class="w-4 h-4 text-slate-400 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" /></svg>
          </button>
        </div>

        <!-- Nút kính lúp Thực hiện -->
        <div class="w-full sm:w-auto">
          <button
            @click="executeReport"
            :disabled="loading"
            class="w-full sm:w-auto px-5 py-2 bg-blue-600 hover:bg-blue-700 disabled:opacity-60 text-white rounded-lg font-bold text-sm shadow-sm flex items-center justify-center gap-2 transition-colors whitespace-nowrap"
          >
            <svg v-if="loading" class="w-4 h-4 animate-spin shrink-0" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
            </svg>
            <svg v-else class="w-4 h-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.2" d="M21 21l-4.35-4.35M17 11A6 6 0 115 11a6 6 0 0112 0z" />
            </svg>
            <span>{{ loading ? 'Đang tải...' : 'Thực hiện' }}</span>
          </button>
        </div>
      </div>
    </div>

    <!-- Report Summary Bar -->
    <div v-if="hasExecuted" class="px-6 py-2.5 bg-blue-50/70 border-b border-blue-100 flex flex-wrap items-center justify-between gap-3 text-xs shrink-0">
      <div class="flex items-center gap-3">
        <span class="font-bold text-blue-900 text-sm">{{ executedMeta.title }}</span>
        <span class="px-2 py-0.5 bg-white border border-blue-200 text-blue-700 rounded font-mono font-semibold">{{ executedMeta.formCode }}</span>
        <span class="text-slate-600">
          Kỳ báo cáo: <strong>{{ formatDisplayDate(executedRange.fromDate) }}</strong>
          <template v-if="executedRange.fromDate !== executedRange.toDate">
            - <strong>{{ formatDisplayDate(executedRange.toDate) }}</strong>
          </template>
        </span>
      </div>
      <div class="flex flex-wrap items-center gap-4 text-slate-700">
        <span>Số dòng: <strong class="text-slate-900">{{ reportSummary.totalRows.toLocaleString('vi-VN') }}</strong></span>
        <span>Số chứng từ: <strong class="text-blue-700">{{ reportSummary.distinctDocuments.toLocaleString('vi-VN') }}</strong></span>
        <span>Tổng thùng: <strong class="text-emerald-700">{{ reportSummary.totalSoLuongThung.toLocaleString('vi-VN') }}</strong></span>
      </div>
    </div>

    <!-- Report Table Area -->
    <div class="flex-1 overflow-auto custom-scrollbar">
      <div v-if="!hasExecuted && !loading" class="h-full flex flex-col items-center justify-center text-slate-400 p-8 text-center">
        <svg class="w-14 h-14 mb-3 text-slate-300" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M21 21l-4.35-4.35M17 11A6 6 0 115 11a6 6 0 0112 0z" />
        </svg>
        <p class="text-base font-semibold text-slate-600">Chọn điều kiện lọc và nhấn nút "Thực hiện"</p>
        <p class="text-sm text-slate-400 mt-1">Báo cáo sẽ hiển thị đúng định dạng mẫu theo loại nhập xuất đã chọn.</p>
      </div>

      <div v-else-if="loading" class="h-full flex items-center justify-center p-10 text-slate-500">
        <div class="flex items-center gap-3">
          <div class="animate-spin rounded-full h-7 w-7 border-b-2 border-blue-600"></div>
          <span class="font-medium">Đang tổng hợp dữ liệu báo cáo...</span>
        </div>
      </div>

      <div v-else-if="reportRows.length === 0" class="h-full flex flex-col items-center justify-center text-slate-400 p-8 text-center">
        <p class="text-base font-semibold text-slate-600">Không có dữ liệu phát sinh phù hợp với điều kiện lọc</p>
        <p class="text-sm text-slate-400 mt-1">Vui lòng thử điều chỉnh khoảng thời gian, kho, số xe hoặc mã sản phẩm.</p>
      </div>

      <table v-else class="w-full text-left border-collapse text-xs sm:text-sm whitespace-nowrap">
        <thead class="bg-[#9DC3E6]/60 sticky top-0 z-10 shadow-sm">
          <tr>
            <th
              v-for="col in activeColumns"
              :key="col.key"
              :class="col.align === 'right' ? 'text-right' : (col.align === 'center' ? 'text-center' : 'text-left')"
              class="py-3 px-3 font-bold text-slate-800 border-b border-r border-slate-300/80 uppercase text-[11px]"
            >
              {{ col.label }}
            </th>
          </tr>
        </thead>
        <tbody class="divide-y divide-slate-200 bg-white">
          <tr v-for="row in reportRows" :key="row.id" class="hover:bg-blue-50/50 transition-colors">
            <td
              v-for="col in activeColumns"
              :key="col.key"
              :class="[
                col.align === 'right' ? 'text-right font-semibold' : (col.align === 'center' ? 'text-center' : 'text-left'),
                col.wrap ? 'whitespace-normal min-w-[220px]' : '',
                col.key === 'kiemTraDate' && row.kiemTraDate === 'Đã hết hạn' ? 'text-red-600 font-bold bg-red-50' : '',
                col.key === 'kiemTraDate' && row.kiemTraDate === 'OK' ? 'text-emerald-700 font-semibold' : ''
              ]"
              class="py-2.5 px-3 border-r border-slate-200/80 text-slate-700"
            >
              {{ formatCellValue(row, col) }}
            </td>
          </tr>
        </tbody>
        <tfoot class="bg-slate-100 sticky bottom-0 z-10 border-t-2 border-slate-300 font-bold text-slate-900">
          <tr>
            <td
              v-for="(col, idx) in activeColumns"
              :key="col.key"
              :class="col.align === 'right' ? 'text-right' : (col.align === 'center' ? 'text-center' : 'text-left')"
              class="py-3 px-3 border-r border-slate-300/80"
            >
              <template v-if="idx === 0">TỔNG</template>
              <template v-else-if="col.sumField === 'soLuongThung'">
                {{ reportSummary.totalSoLuongThung.toLocaleString('vi-VN') }}
              </template>
              <template v-else-if="col.sumField === 'soThungThucTe'">
                {{ reportSummary.totalSoThungThucTe.toLocaleString('vi-VN') }}
              </template>
            </td>
          </tr>
        </tfoot>
      </table>
    </div>

    <!-- Modal Chọn Kho -->
    <div v-if="showKhoModal" class="fixed inset-0 z-50 bg-black/50 backdrop-blur-[1px] flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl shadow-xl w-full max-w-lg max-h-[82vh] flex flex-col overflow-hidden">
        <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between bg-slate-50">
          <div>
            <h3 class="text-base font-bold text-slate-800">Chọn kho hàng</h3>
            <p class="text-xs text-slate-500">Không chọn kho nào hoặc chọn tất cả đều tương đương Tất cả kho</p>
          </div>
          <button @click="showKhoModal = false" class="p-1.5 text-slate-400 hover:text-slate-600 rounded-lg hover:bg-slate-200">
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
          </button>
        </div>

        <div class="p-4 border-b border-slate-100 flex flex-col sm:flex-row gap-2">
          <input
            v-model="khoSearch"
            type="text"
            placeholder="Tìm tên kho..."
            class="flex-1 px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          <div class="flex gap-2">
            <button @click="selectAllKhos" type="button" class="px-3 py-2 text-xs font-semibold bg-blue-50 text-blue-700 border border-blue-200 rounded-lg hover:bg-blue-100">
              Select tất cả
            </button>
            <button @click="tempSelectedKhoIds = []" type="button" class="px-3 py-2 text-xs font-semibold bg-slate-100 text-slate-600 border border-slate-200 rounded-lg hover:bg-slate-200">
              Bỏ chọn
            </button>
          </div>
        </div>

        <div class="flex-1 overflow-auto px-3 pb-3 pt-0">
          <table class="w-full text-sm border-collapse">
            <thead class="bg-slate-100 sticky top-0 z-10 shadow-[0_1px_0_0_#e2e8f0]">
              <tr>
                <th class="w-10 py-2.5 px-3 border-b border-slate-200 text-center bg-slate-100">Chọn</th>
                <th class="py-2.5 px-3 border-b border-slate-200 text-left font-semibold text-slate-700 bg-slate-100">Tên kho</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr
                v-for="k in filteredKhos"
                :key="k.id"
                @click="toggleTempKho(k.id)"
                class="cursor-pointer hover:bg-blue-50/60 transition-colors"
              >
                <td class="py-2.5 px-3 text-center">
                  <input
                    type="checkbox"
                    :checked="tempSelectedKhoIds.includes(k.id)"
                    @click.stop="toggleTempKho(k.id)"
                    class="w-4 h-4 text-blue-600 rounded border-slate-300"
                  />
                </td>
                <td class="py-2.5 px-3 font-medium text-slate-800">{{ k.tenKho }}</td>
              </tr>
              <tr v-if="filteredKhos.length === 0">
                <td colspan="2" class="py-6 text-center text-slate-400">Không tìm thấy kho phù hợp</td>
              </tr>
            </tbody>
          </table>
        </div>

        <div class="px-5 py-3.5 border-t border-slate-200 bg-slate-50 flex items-center justify-between">
          <span class="text-xs text-slate-600">
            Đang chọn: <strong>{{ tempSelectedKhoIds.length === 0 || tempSelectedKhoIds.length === filterOptions.khohangs.length ? 'Tất cả' : `${tempSelectedKhoIds.length} kho` }}</strong>
          </span>
          <div class="flex gap-2">
            <button @click="showKhoModal = false" class="px-4 py-2 text-sm font-medium text-slate-600 bg-white border border-slate-300 rounded-lg hover:bg-slate-50">Hủy</button>
            <button @click="confirmKhoModal" class="px-4 py-2 text-sm font-bold text-white bg-blue-600 rounded-lg hover:bg-blue-700">Áp dụng</button>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal Chọn Mã Sản Phẩm -->
    <div v-if="showProductModal" class="fixed inset-0 z-50 bg-black/50 backdrop-blur-[1px] flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl shadow-xl w-full max-w-2xl max-h-[85vh] flex flex-col overflow-hidden">
        <div class="px-5 py-4 border-b border-slate-200 flex items-center justify-between bg-slate-50">
          <div>
            <h3 class="text-base font-bold text-slate-800">Chọn mã sản phẩm</h3>
            <p class="text-xs text-slate-500">Chọn một hoặc nhiều mã sản phẩm để lọc, mặc định là Tất cả</p>
          </div>
          <button @click="showProductModal = false" class="p-1.5 text-slate-400 hover:text-slate-600 rounded-lg hover:bg-slate-200">
            <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
          </button>
        </div>

        <div class="p-4 border-b border-slate-100 flex flex-col sm:flex-row gap-2">
          <input
            v-model="productSearch"
            type="text"
            placeholder="Tìm theo mã hoặc tên sản phẩm..."
            class="flex-1 px-3 py-2 border border-slate-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
          <div class="flex gap-2">
            <button @click="selectAllProducts" type="button" class="px-3 py-2 text-xs font-semibold bg-blue-50 text-blue-700 border border-blue-200 rounded-lg hover:bg-blue-100">
              Select tất cả
            </button>
            <button @click="tempSelectedProductCodes = []" type="button" class="px-3 py-2 text-xs font-semibold bg-slate-100 text-slate-600 border border-slate-200 rounded-lg hover:bg-slate-200">
              Bỏ chọn
            </button>
          </div>
        </div>

        <div class="flex-1 overflow-auto px-3 pb-3 pt-0">
          <table class="w-full text-sm border-collapse">
            <thead class="bg-slate-100 sticky top-0 z-10 shadow-[0_1px_0_0_#e2e8f0]">
              <tr>
                <th class="w-10 py-2.5 px-3 border-b border-slate-200 text-center bg-slate-100">Chọn</th>
                <th class="py-2.5 px-3 border-b border-slate-200 text-left font-semibold text-slate-700 w-32 bg-slate-100">Mã sản phẩm</th>
                <th class="py-2.5 px-3 border-b border-slate-200 text-left font-semibold text-slate-700 bg-slate-100">Tên sản phẩm</th>
                <th class="py-2.5 px-3 border-b border-slate-200 text-center font-semibold text-slate-700 w-24 bg-slate-100">Loại</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr
                v-for="sp in filteredProducts"
                :key="sp.maSanPham"
                @click="toggleTempProduct(sp.maSanPham)"
                class="cursor-pointer hover:bg-blue-50/60 transition-colors"
              >
                <td class="py-2 px-3 text-center">
                  <input
                    type="checkbox"
                    :checked="tempSelectedProductCodes.includes(sp.maSanPham)"
                    @click.stop="toggleTempProduct(sp.maSanPham)"
                    class="w-4 h-4 text-blue-600 rounded border-slate-300"
                  />
                </td>
                <td class="py-2 px-3 font-mono font-semibold text-blue-700">{{ sp.maSanPham }}</td>
                <td class="py-2 px-3 text-slate-800">{{ sp.tenSanPham }}</td>
                <td class="py-2 px-3 text-center text-xs text-slate-500">{{ sp.loaiSanPham || 'Thành phẩm' }}</td>
              </tr>
              <tr v-if="filteredProducts.length === 0">
                <td colspan="4" class="py-6 text-center text-slate-400">Không tìm thấy sản phẩm phù hợp</td>
              </tr>
            </tbody>
          </table>
        </div>

        <div class="px-5 py-3.5 border-t border-slate-200 bg-slate-50 flex items-center justify-between">
          <span class="text-xs text-slate-600">
            Đang chọn: <strong>{{ tempSelectedProductCodes.length === 0 || tempSelectedProductCodes.length === filterOptions.sanphams.length ? 'Tất cả' : `${tempSelectedProductCodes.length} mã` }}</strong>
          </span>
          <div class="flex gap-2">
            <button @click="showProductModal = false" class="px-4 py-2 text-sm font-medium text-slate-600 bg-white border border-slate-300 rounded-lg hover:bg-slate-50">Hủy</button>
            <button @click="confirmProductModal" class="px-4 py-2 text-sm font-bold text-white bg-blue-600 rounded-lg hover:bg-blue-700">Áp dụng</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRuntimeConfig } from '#app'

const props = defineProps({
  defaultKhohangId: {
    type: [Number, String, null],
    default: null
  }
})

defineEmits(['close'])

const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl

const reportTypes = [
  {
    value: 'xuat-khach-hang',
    label: 'Xuất khách hàng',
    title: 'XUẤT KHÁCH HÀNG',
    sheetName: 'XUẤT KHÁCH HÀNG',
    formCode: 'TM.WH.FO.10',
    countLabel: 'Số lượng Shipment:'
  },
  {
    value: 'nhap-khach-hang',
    label: 'Nhập khách hàng',
    title: 'NHẬP HÀNG TRẢ VỀ',
    sheetName: 'NHẬP KHÁCH HÀNG',
    formCode: 'TM.WH.FO.09',
    countLabel: 'Số lượng Shipment:'
  },
  {
    value: 'xuat-trung-chuyen',
    label: 'Xuất trung chuyển',
    title: 'XUẤT TRUNG CHUYỂN',
    sheetName: 'XUẤT TRUNG CHUYỂN',
    formCode: 'TM.WH.FO.08',
    countLabel: 'Số lượng STO:'
  },
  {
    value: 'nhap-trung-chuyen',
    label: 'Nhập trung chuyển',
    title: 'NHẬP HÀNG TRUNG CHUYỂN',
    sheetName: 'NHẬP TRUNG CHUYỂN',
    formCode: 'TM.WH.FO.07',
    countLabel: 'Số lượng STO:'
  }
]

const columnsByType = {
  'xuat-khach-hang': [
    { key: 'ngay', label: 'NGÀY', type: 'date', align: 'center', width: 13 },
    { key: 'caLamViec', label: 'CA LV', align: 'center', width: 9 },
    { key: 'dms', label: 'DMS', align: 'center', width: 12 },
    { key: 'soXe', label: 'SỐ XE', align: 'center', width: 14 },
    { key: 'nvt', label: 'NVT', align: 'left', width: 18 },
    { key: 'soShipment', label: 'SỐ SHIPMENT', align: 'center', width: 16 },
    { key: 'maHang', label: 'MÃ HÀNG', align: 'center', width: 13 },
    { key: 'soLuongThung', label: 'SỐ LƯỢNG THÙNG', type: 'number', align: 'right', width: 16, sumField: 'soLuongThung' },
    { key: 'tenHang', label: 'TÊN HÀNG', align: 'left', wrap: true, width: 36 },
    { key: 'hanSuDung', label: 'HẠN SỬ DỤNG', type: 'date', align: 'center', width: 14 },
    { key: 'soThungThucTe', label: 'SỐ THÙNG THỰC TẾ', type: 'number', align: 'right', width: 18, sumField: 'soThungThucTe' },
    { key: 'khoXuat', label: 'KHO XUẤT', align: 'center', width: 12 },
    { key: 'kiemTraDate', label: 'KIỂM TRA DATE', align: 'center', width: 16 }
  ],
  'nhap-khach-hang': [
    { key: 'ngay', label: 'NGÀY', type: 'date', align: 'center', width: 13 },
    { key: 'caLamViec', label: 'CA LV', align: 'center', width: 9 },
    { key: 'nguoiLayLoad', label: 'NGƯỜI LẤY LOAD ĐỎ', align: 'left', width: 20 },
    { key: 'shipDaTra', label: 'SHIP ĐÃ TRẢ', align: 'center', width: 15 },
    { key: 'nvt', label: 'NVT', align: 'left', width: 18 },
    { key: 'soShipment', label: 'SHIP NHẬP', align: 'center', width: 16 },
    { key: 'maHang', label: 'MÃ HÀNG', align: 'center', width: 13 },
    { key: 'soLuongThung', label: 'SỐ LƯỢNG THÙNG', type: 'number', align: 'right', width: 16, sumField: 'soLuongThung' },
    { key: 'tenHang', label: 'TÊN HÀNG', align: 'left', wrap: true, width: 36 },
    { key: 'hanSuDung', label: 'HẠN SỬ DỤNG', type: 'date', align: 'center', width: 14 },
    { key: 'soThungThucTe', label: 'SỐ THÙNG THỰC TẾ', type: 'number', align: 'right', width: 18, sumField: 'soThungThucTe' },
    { key: 'khoNhap', label: 'KHO NHẬP', align: 'center', width: 12 },
    { key: 'hang11', label: 'HÀNG 1:1', align: 'center', width: 16 },
    { key: 'kiemTraDate', label: 'KIỂM TRA DATE', align: 'center', width: 16 }
  ],
  'xuat-trung-chuyen': [
    { key: 'ngay', label: 'NGÀY', type: 'date', align: 'center', width: 13 },
    { key: 'caLamViec', label: 'CA LV', align: 'center', width: 9 },
    { key: 'soXe', label: 'SỐ XE', align: 'center', width: 14 },
    { key: 'nvt', label: 'NVT', align: 'left', width: 18 },
    { key: 'soPO', label: 'SỐ PO', align: 'center', width: 16 },
    { key: 'soPhieuXuat', label: 'SỐ PHIẾU XUẤT', align: 'center', width: 16 },
    { key: 'khoXuat', label: 'KHO XUẤT', align: 'center', width: 12 },
    { key: 'khoNhap', label: 'KHO NHẬP', align: 'center', width: 12 },
    { key: 'maHang', label: 'MÃ SẢN PHẨM', align: 'center', width: 14 },
    { key: 'soLuongThung', label: 'SỐ THÙNG', type: 'number', align: 'right', width: 13, sumField: 'soLuongThung' },
    { key: 'tenHang', label: 'TÊN SẢN PHẨM', align: 'left', wrap: true, width: 36 },
    { key: 'ngaySanXuat', label: 'NGÀY SẢN XUẤT', type: 'date', align: 'center', width: 15 },
    { key: 'hanSuDung', label: 'HẠN SỬ DỤNG', type: 'date', align: 'center', width: 14 },
    { key: 'soThungThucTe', label: 'SỐ THÙNG THỰC TẾ', type: 'number', align: 'right', width: 18, sumField: 'soThungThucTe' },
    { key: 'wh', label: 'WH', align: 'center', width: 10 },
    { key: 'kiemTraDate', label: 'KIỂM TRA DATE', align: 'center', width: 16 }
  ],
  'nhap-trung-chuyen': [
    { key: 'ngay', label: 'NGÀY', type: 'date', align: 'center', width: 13 },
    { key: 'caLamViec', label: 'CA LV', align: 'center', width: 9 },
    { key: 'soXe', label: 'SỐ XE', align: 'center', width: 14 },
    { key: 'nvt', label: 'NVT', align: 'left', width: 18 },
    { key: 'soPO', label: 'SỐ PO', align: 'center', width: 16 },
    { key: 'soPhieuXuat', label: 'SỐ PHIẾU XUẤT', align: 'center', width: 16 },
    { key: 'soPhieuNhap', label: 'SỐ PHIẾU NHẬP', align: 'center', width: 16 },
    { key: 'khoXuat', label: 'KHO XUẤT', align: 'center', width: 12 },
    { key: 'khoNhap', label: 'KHO NHẬP', align: 'center', width: 12 },
    { key: 'maHang', label: 'MÃ SẢN PHẨM', align: 'center', width: 14 },
    { key: 'soLuongThung', label: 'SỐ THÙNG', type: 'number', align: 'right', width: 13, sumField: 'soLuongThung' },
    { key: 'tenHang', label: 'TÊN SẢN PHẨM', align: 'left', wrap: true, width: 36 },
    { key: 'ngaySanXuat', label: 'NGÀY SẢN XUẤT', type: 'date', align: 'center', width: 15 },
    { key: 'hanSuDung', label: 'HẠN SỬ DỤNG', type: 'date', align: 'center', width: 14 },
    { key: 'soThungThucTe', label: 'SỐ THÙNG THỰC TẾ', type: 'number', align: 'right', width: 18, sumField: 'soThungThucTe' },
    { key: 'wh', label: 'WH', align: 'center', width: 10 },
    { key: 'kiemTraDate', label: 'KIỂM TRA DATE', align: 'center', width: 16 }
  ]
}

const getTodayStr = () => {
  const now = new Date()
  const y = now.getFullYear()
  const m = String(now.getMonth() + 1).padStart(2, '0')
  const d = String(now.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

const selectedReportType = ref('xuat-khach-hang')
const executedReportType = ref('xuat-khach-hang')
const dateMode = ref('single') // 'single' | 'range'
const singleDate = ref(getTodayStr())
const fromDate = ref(getTodayStr())
const toDate = ref(getTodayStr())
const soXeInput = ref('')

const filterOptions = ref({
  khohangs: [],
  sanphams: [],
  soXes: []
})

// Empty array means "Tất cả"
const selectedKhoIds = ref([])
const selectedProductCodes = ref([])

// Kho Modal
const showKhoModal = ref(false)
const khoSearch = ref('')
const tempSelectedKhoIds = ref([])

// Product Modal
const showProductModal = ref(false)
const productSearch = ref('')
const tempSelectedProductCodes = ref([])

// Report Data
const loading = ref(false)
const exporting = ref(false)
const hasExecuted = ref(false)
const reportRows = ref([])
const executedRange = ref({ fromDate: getTodayStr(), toDate: getTodayStr() })
const reportSummary = ref({
  totalRows: 0,
  totalSoLuongThung: 0,
  totalSoThungThucTe: 0,
  distinctDocuments: 0
})

const executedMeta = computed(() => {
  return reportTypes.find(r => r.value === executedReportType.value) || reportTypes[0]
})

const activeColumns = computed(() => {
  return columnsByType[executedReportType.value] || columnsByType['xuat-khach-hang']
})

const khoSelectionLabel = computed(() => {
  if (selectedKhoIds.value.length === 0) return 'Tất cả'
  if (selectedKhoIds.value.length === 1) {
    const found = filterOptions.value.khohangs.find(k => k.id === selectedKhoIds.value[0])
    return found ? found.tenKho : '1 kho'
  }
  return `Đã chọn ${selectedKhoIds.value.length} kho`
})

const productSelectionLabel = computed(() => {
  if (selectedProductCodes.value.length === 0) return 'Tất cả'
  if (selectedProductCodes.value.length === 1) return selectedProductCodes.value[0]
  return `Đã chọn ${selectedProductCodes.value.length} mã`
})

const filteredKhos = computed(() => {
  const q = khoSearch.value.trim().toLowerCase()
  if (!q) return filterOptions.value.khohangs
  return filterOptions.value.khohangs.filter(k => (k.tenKho || '').toLowerCase().includes(q))
})

const filteredProducts = computed(() => {
  const q = productSearch.value.trim().toLowerCase()
  if (!q) return filterOptions.value.sanphams
  return filterOptions.value.sanphams.filter(s =>
    (s.maSanPham || '').toLowerCase().includes(q)
    || (s.tenSanPham || '').toLowerCase().includes(q)
  )
})

const selectReportType = (val) => {
  selectedReportType.value = val
}

const openKhoModal = () => {
  khoSearch.value = ''
  tempSelectedKhoIds.value = [...selectedKhoIds.value]
  showKhoModal.value = true
}

const toggleTempKho = (id) => {
  const idx = tempSelectedKhoIds.value.indexOf(id)
  if (idx >= 0) tempSelectedKhoIds.value.splice(idx, 1)
  else tempSelectedKhoIds.value.push(id)
}

const selectAllKhos = () => {
  const visibleIds = filteredKhos.value.map(k => k.id)
  const merged = new Set([...tempSelectedKhoIds.value, ...visibleIds])
  tempSelectedKhoIds.value = Array.from(merged)
}

const confirmKhoModal = () => {
  if (tempSelectedKhoIds.value.length === filterOptions.value.khohangs.length) {
    selectedKhoIds.value = []
  } else {
    selectedKhoIds.value = [...tempSelectedKhoIds.value]
  }
  showKhoModal.value = false
}

const openProductModal = () => {
  productSearch.value = ''
  tempSelectedProductCodes.value = [...selectedProductCodes.value]
  showProductModal.value = true
}

const toggleTempProduct = (code) => {
  const idx = tempSelectedProductCodes.value.indexOf(code)
  if (idx >= 0) tempSelectedProductCodes.value.splice(idx, 1)
  else tempSelectedProductCodes.value.push(code)
}

const selectAllProducts = () => {
  const visibleCodes = filteredProducts.value.map(s => s.maSanPham)
  const merged = new Set([...tempSelectedProductCodes.value, ...visibleCodes])
  tempSelectedProductCodes.value = Array.from(merged)
}

const confirmProductModal = () => {
  if (tempSelectedProductCodes.value.length === filterOptions.value.sanphams.length) {
    selectedProductCodes.value = []
  } else {
    selectedProductCodes.value = [...tempSelectedProductCodes.value]
  }
  showProductModal.value = false
}

const fetchFilterOptions = async () => {
  try {
    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/BaoCaoNhapXuatFilterOptions`)
    if (res) {
      filterOptions.value = {
        khohangs: res.khohangs || [],
        sanphams: res.sanphams || [],
        soXes: res.soXes || []
      }
    }
  } catch (err) {
    console.error('Lỗi tải danh mục lọc báo cáo nhập xuất:', err)
  }
}

const executeReport = async () => {
  const effectiveFrom = dateMode.value === 'single' ? singleDate.value : fromDate.value
  const effectiveTo = dateMode.value === 'single' ? singleDate.value : toDate.value

  if (!effectiveFrom || !effectiveTo) {
    alert('Vui lòng chọn ngày báo cáo!')
    return
  }
  if (effectiveTo < effectiveFrom) {
    alert('Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!')
    return
  }

  loading.value = true
  try {
    const params = new URLSearchParams({
      reportType: selectedReportType.value,
      fromDate: effectiveFrom,
      toDate: effectiveTo
    })
    if (selectedKhoIds.value.length > 0) {
      params.set('khohangIds', selectedKhoIds.value.join(','))
    }
    if (selectedProductCodes.value.length > 0) {
      params.set('maSanPhams', selectedProductCodes.value.join(','))
    }
    if (soXeInput.value && soXeInput.value.trim()) {
      params.set('soXe', soXeInput.value.trim())
    }

    const res = await $fetch(`${apiBase}/PhatSinhSanPhams/BaoCaoNhapXuat?${params.toString()}`)
    executedReportType.value = selectedReportType.value
    executedRange.value = { fromDate: effectiveFrom, toDate: effectiveTo }
    reportRows.value = res?.items || []
    reportSummary.value = res?.summary || {
      totalRows: reportRows.value.length,
      totalSoLuongThung: 0,
      totalSoThungThucTe: 0,
      distinctDocuments: 0
    }
    hasExecuted.value = true
  } catch (err) {
    console.error(err)
    alert(err?.response?._data?.message || 'Có lỗi xảy ra khi tải báo cáo nhập xuất.')
  } finally {
    loading.value = false
  }
}

const formatDisplayDate = (dateStr) => {
  if (!dateStr) return ''
  let clean = String(dateStr)
  if (clean.endsWith('Z')) clean = clean.slice(0, -1)
  const d = new Date(clean)
  if (isNaN(d.getTime())) return ''
  const dd = String(d.getDate()).padStart(2, '0')
  const mm = String(d.getMonth() + 1).padStart(2, '0')
  const yyyy = d.getFullYear()
  return `${dd}/${mm}/${yyyy}`
}

const formatCellValue = (row, col) => {
  const val = row[col.key]
  if (val === null || val === undefined || val === '') return ''
  if (col.type === 'date') return formatDisplayDate(val)
  if (col.type === 'number') return Number(val).toLocaleString('vi-VN')
  return val
}

const exportExcel = async () => {
  if (!hasExecuted.value || reportRows.value.length === 0) return
  exporting.value = true
  try {
    const ExcelJSModule = await import('exceljs')
    const ExcelJS = ExcelJSModule.default || ExcelJSModule
    const wb = new ExcelJS.Workbook()
    const meta = executedMeta.value
    const cols = activeColumns.value
    const ws = wb.addWorksheet(meta.sheetName, {
      views: [{ state: 'frozen', ySplit: 3 }]
    })

    const totalCols = cols.length
    const thinBorder = {
      top: { style: 'thin', color: { argb: 'FF000000' } },
      left: { style: 'thin', color: { argb: 'FF000000' } },
      bottom: { style: 'thin', color: { argb: 'FF000000' } },
      right: { style: 'thin', color: { argb: 'FF000000' } }
    }

    // Set column widths
    ws.columns = cols.map(c => ({ key: c.key, width: c.width || 14 }))

    // Row 1: Logo area + Title banner + Form code
    ws.getRow(1).height = 36
    const titleStartCol = Math.min(6, Math.max(2, Math.floor(totalCols / 3)))
    const titleEndCol = totalCols - 1
    ws.mergeCells(1, titleStartCol, 1, titleEndCol)
    const titleCell = ws.getCell(1, titleStartCol)
    titleCell.value = meta.title
    titleCell.font = { name: 'Times New Roman', size: 18, bold: true, color: { argb: 'FF000000' } }
    titleCell.alignment = { horizontal: 'center', vertical: 'middle' }
    titleCell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFBDD7EE' } }

    const codeCell = ws.getCell(1, totalCols)
    codeCell.value = meta.formCode
    codeCell.font = { name: 'Times New Roman', size: 11, bold: true }
    codeCell.alignment = { horizontal: 'center', vertical: 'middle' }

    // Try embedding logo if available
    try {
      const logoRes = await fetch('/logo-thanhmy.png')
      if (logoRes.ok) {
        const blob = await logoRes.blob()
        const arrBuf = await blob.arrayBuffer()
        const imageId = wb.addImage({ buffer: arrBuf, extension: 'png' })
        ws.addImage(imageId, {
          tl: { col: 0, row: 0 },
          ext: { width: 120, height: 42 }
        })
      }
    } catch {
      // Ignore if logo asset is not present
    }

    // Row 2: Period & Document Count
    ws.getRow(2).height = 22
    const periodText = executedRange.value.fromDate === executedRange.value.toDate
      ? `Ngày: ${formatDisplayDate(executedRange.value.fromDate)}`
      : `Từ ngày: ${formatDisplayDate(executedRange.value.fromDate)} - Đến ngày: ${formatDisplayDate(executedRange.value.toDate)}`
    ws.getCell(2, 1).value = periodText
    ws.getCell(2, 1).font = { name: 'Times New Roman', size: 10, italic: true }

    const countLabelCol = Math.max(4, Math.min(5, totalCols - 2))
    ws.getCell(2, countLabelCol).value = meta.countLabel
    ws.getCell(2, countLabelCol).font = { name: 'Times New Roman', size: 10, bold: true }
    ws.getCell(2, countLabelCol).alignment = { horizontal: 'right', vertical: 'middle' }
    ws.getCell(2, countLabelCol + 1).value = reportSummary.value.distinctDocuments
    ws.getCell(2, countLabelCol + 1).font = { name: 'Times New Roman', size: 11, bold: true, color: { argb: 'FF1D4ED8' } }
    ws.getCell(2, countLabelCol + 1).alignment = { horizontal: 'center', vertical: 'middle' }

    // Row 3: Table Header
    const headerRow = ws.getRow(3)
    headerRow.height = 28
    cols.forEach((col, i) => {
      const cell = headerRow.getCell(i + 1)
      cell.value = col.label
      cell.font = { name: 'Times New Roman', size: 10, bold: true, color: { argb: 'FF000000' } }
      cell.alignment = { horizontal: 'center', vertical: 'middle', wrapText: true }
      cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FF9DC3E6' } }
      cell.border = thinBorder
    })

    // Data Rows
    reportRows.value.forEach((row) => {
      const r = ws.addRow(
        cols.map(col => {
          const val = row[col.key]
          if (val === null || val === undefined || val === '') return ''
          if (col.type === 'date') return formatDisplayDate(val)
          if (col.type === 'number') return Number(val)
          return val
        })
      )
      r.height = 20
      cols.forEach((col, i) => {
        const cell = r.getCell(i + 1)
        cell.font = { name: 'Times New Roman', size: 10 }
        cell.border = thinBorder
        cell.alignment = {
          horizontal: col.align || 'left',
          vertical: 'middle',
          wrapText: !!col.wrap
        }
        if (col.type === 'number') {
          cell.numFmt = '#,##0'
        }
        if (col.key === 'kiemTraDate' && row.kiemTraDate === 'Đã hết hạn') {
          cell.font = { name: 'Times New Roman', size: 10, bold: true, color: { argb: 'FFDC2626' } }
          cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFFEE2E2' } }
        }
      })
    })

    // Footer Total Row
    const footerRow = ws.addRow(
      cols.map((col, idx) => {
        if (idx === 0) return 'TỔNG'
        if (col.sumField === 'soLuongThung') return reportSummary.value.totalSoLuongThung
        if (col.sumField === 'soThungThucTe') return reportSummary.value.totalSoThungThucTe
        return ''
      })
    )
    footerRow.height = 24
    cols.forEach((col, i) => {
      const cell = footerRow.getCell(i + 1)
      cell.font = { name: 'Times New Roman', size: 11, bold: true }
      cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFF2F2F2' } }
      cell.border = thinBorder
      cell.alignment = { horizontal: col.align || 'left', vertical: 'middle' }
      if (col.type === 'number') {
        cell.numFmt = '#,##0'
      }
    })

    const buffer = await wb.xlsx.writeBuffer()
    const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    const datePart = executedRange.value.fromDate === executedRange.value.toDate
      ? executedRange.value.fromDate
      : `${executedRange.value.fromDate}_den_${executedRange.value.toDate}`
    a.download = `BaoCao_${executedReportType.value}_${datePart}.xlsx`
    document.body.appendChild(a)
    a.click()
    document.body.removeChild(a)
    URL.revokeObjectURL(url)
  } catch (err) {
    console.error('Lỗi kết xuất Excel:', err)
    alert('Có lỗi xảy ra khi kết xuất file Excel.')
  } finally {
    exporting.value = false
  }
}

onMounted(() => {
  fetchFilterOptions()
})
</script>
