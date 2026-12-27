<template>
  <div class="max-w-xl mx-auto">
    <div class="bg-white rounded-2xl shadow-sm border border-slate-200 p-4 sm:p-8">
      <h1 class="text-xl sm:text-2xl font-bold text-slate-800 mb-6 text-center">Đăng ký & Chứng từ</h1>
      
      <div v-if="loading" class="text-center py-10">
        <div class="animate-spin rounded-full h-10 w-10 border-b-2 border-blue-600 mx-auto"></div>
        <p class="mt-4 text-slate-500">Đang kiểm tra thông tin...</p>
      </div>

      <div v-else class="space-y-5">
        <div>
          <label class="block text-sm font-semibold text-slate-700 mb-1">Kho hàng</label>
          <select v-model="driverKhohangId" class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none">
            <option value="" disabled>{{ activeKhohangs.length > 0 ? '-- Chọn kho --' : '-- Chưa có kho nào hoạt động --' }}</option>
            <option v-for="kho in activeKhohangs" :key="kho.id" :value="kho.id">{{ kho.tenKho }}</option>
          </select>
        </div>
        
        <div>
          <label class="block text-sm font-semibold text-slate-700 mb-1">Biển số xe</label>
          <input v-model="driverBienSo" type="text" class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none uppercase" placeholder="Ví dụ: 29A-123.45">
        </div>
        <!-- Lý do -->
        <div>
          <label class="block text-xs font-semibold text-slate-600 uppercase mb-2">Lý do chính</label>
          <div class="flex gap-6 mb-4">
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="radio" v-model="driverLyDo" value="Nhập hàng" class="text-blue-600 w-5 h-5">
              <span class="text-base font-medium text-slate-700">Nhập hàng</span>
            </label>
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="radio" v-model="driverLyDo" value="Xuất hàng" class="text-blue-600 w-5 h-5">
              <span class="text-base font-medium text-slate-700">Xuất hàng</span>
            </label>
          </div>
          
          <!-- Phân loại Nhập hàng -->
          <div v-if="driverLyDo === 'Nhập hàng'" class="flex flex-col gap-3 pl-1 mb-3">
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverNhapTrungChuyen" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Nhập hàng trung chuyển <span class="text-xs text-slate-400 font-normal">(Transfer Out & STO)</span></span>
            </label>
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverNhapHangTraVe" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Nhập hàng trả về <span class="text-xs text-slate-400 font-normal">(Shipment)</span></span>
            </label>
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverNhapVo" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Nhập vỏ</span>
            </label>
          </div>

          <!-- Phân loại Xuất hàng -->
          <div v-else-if="driverLyDo === 'Xuất hàng'" class="flex flex-col gap-3 pl-1 mb-3">
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverXuatKhachHang" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Xuất khách hàng <span class="text-xs text-slate-400 font-normal">(Số Shipment)</span></span>
            </label>
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverXuatTrungChuyen" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Xuất trung chuyển <span class="text-xs text-slate-400 font-normal">(Transfer Out & STO)</span></span>
            </label>
            <div class="border-t border-slate-200 pt-2.5 mt-1 flex flex-col gap-2.5">
              <label class="flex items-center gap-2 cursor-pointer">
                <input type="checkbox" v-model="driverNhapVo" class="text-blue-600 w-5 h-5 rounded border-gray-300">
                <span class="text-sm font-medium text-slate-600">Kèm Nhập vỏ</span>
              </label>
              <label class="flex items-center gap-2 cursor-pointer">
                <input type="checkbox" v-model="driverNhapHangTraVe" class="text-blue-600 w-5 h-5 rounded border-gray-300">
                <span class="text-sm font-medium text-slate-600">Kèm Nhập hàng trả về</span>
              </label>
            </div>
          </div>

          <!-- Khi chưa chọn Lý do chính vẫn cho thấy tùy chọn phụ -->
          <div v-else class="flex flex-col gap-3">
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverNhapVo" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Nhập vỏ</span>
            </label>
            <label class="flex items-center gap-2 cursor-pointer">
              <input type="checkbox" v-model="driverNhapHangTraVe" class="text-blue-600 w-5 h-5 rounded border-gray-300">
              <span class="text-base font-medium text-slate-700">Nhập hàng trả về</span>
            </label>
          </div>
        </div>
        
        <!-- Chứng từ Nhập hàng trung chuyển (Transfer Out & STO) -->
        <div v-if="driverLyDo === 'Nhập hàng' && driverNhapTrungChuyen" class="space-y-4 bg-slate-50 p-4 rounded-xl border border-slate-200">
          <label class="block text-xs font-semibold text-slate-600 uppercase">Chứng từ Nhập hàng trung chuyển</label>
          <div v-for="(item, index) in nhapHangItems" :key="index" class="pb-2 border-b border-slate-200/70 last:border-b-0 last:pb-0">
            <div class="flex flex-col sm:flex-row gap-2.5 relative group">
              <div class="flex-1">
                <input v-model="item.soTransferOut" type="text" class="w-full px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số Transfer Out">
              </div>
              <div class="flex-1 flex items-center gap-2">
                <input v-model="item.soSTO" type="text" class="w-full min-w-0 px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số STO">
                <DocumentAttachButtons
                  :is-mobile-or-tablet="isMobileOrTablet"
                  :count="item.files.length"
                  @files-selected="(files) => addFilesToItem(item, files)"
                />
              </div>
              <button @click="removeNhapHangItem(index)" v-if="nhapHangItems.length > 1" type="button" class="text-red-500 hover:bg-red-100 p-2.5 rounded-lg transition-colors self-end sm:self-center shrink-0">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
              </button>
            </div>
            <DocumentAttachList
              :files="item.files"
              @remove="(fIdx) => removeFileFromItem(item, fIdx)"
              @preview="openImagePreview"
            />
          </div>
          <button @click="addNhapHangItem" type="button" class="w-full py-2.5 border border-dashed border-blue-400 text-blue-600 text-sm font-medium rounded-lg hover:bg-blue-50 transition-colors">
            + Thêm cặp Transfer Out & STO
          </button>
        </div>

        <!-- Chứng từ Xuất khách hàng (Shipment) -->
        <div v-if="driverLyDo === 'Xuất hàng' && driverXuatKhachHang" class="space-y-4 bg-slate-50 p-4 rounded-xl border border-slate-200 mt-4">
          <label class="block text-xs font-semibold text-slate-600 uppercase">Chứng từ Xuất khách hàng</label>
          <div v-for="(item, index) in xuatHangItems" :key="index" class="pb-2 border-b border-slate-200/70 last:border-b-0 last:pb-0">
            <div class="flex items-center gap-2 relative group">
              <div class="flex-1 min-w-0">
                <input v-model="item.soShipment" type="text" class="w-full px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số Shipment">
              </div>
              <DocumentAttachButtons
                :is-mobile-or-tablet="isMobileOrTablet"
                :count="item.files.length"
                @files-selected="(files) => addFilesToItem(item, files)"
              />
              <button @click="removeXuatHangItem(index)" v-if="xuatHangItems.length > 1" type="button" class="text-red-500 hover:bg-red-100 p-2.5 rounded-lg transition-colors shrink-0">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
              </button>
            </div>
            <DocumentAttachList
              :files="item.files"
              @remove="(fIdx) => removeFileFromItem(item, fIdx)"
              @preview="openImagePreview"
            />
          </div>
          <button @click="addXuatHangItem" type="button" class="w-full py-2.5 border border-dashed border-blue-400 text-blue-600 text-sm font-medium rounded-lg hover:bg-blue-50 transition-colors">
            + Thêm Số Shipment
          </button>
        </div>

        <!-- Chứng từ Xuất trung chuyển (Transfer Out & STO) -->
        <div v-if="driverLyDo === 'Xuất hàng' && driverXuatTrungChuyen" class="space-y-4 bg-slate-50 p-4 rounded-xl border border-slate-200 mt-4">
          <label class="block text-xs font-semibold text-slate-600 uppercase">Chứng từ Xuất trung chuyển</label>
          <div v-for="(item, index) in xuatTrungChuyenItems" :key="'xtc'+index" class="pb-2 border-b border-slate-200/70 last:border-b-0 last:pb-0">
            <div class="flex flex-col sm:flex-row gap-2.5 relative group">
              <div class="flex-1">
                <input v-model="item.soTransferOut" type="text" class="w-full px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số Transfer Out">
              </div>
              <div class="flex-1 flex items-center gap-2">
                <input v-model="item.soSTO" type="text" class="w-full min-w-0 px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số STO">
                <DocumentAttachButtons
                  :is-mobile-or-tablet="isMobileOrTablet"
                  :count="item.files.length"
                  @files-selected="(files) => addFilesToItem(item, files)"
                />
              </div>
              <button @click="removeXuatTrungChuyenItem(index)" v-if="xuatTrungChuyenItems.length > 1" type="button" class="text-red-500 hover:bg-red-100 p-2.5 rounded-lg transition-colors self-end sm:self-center shrink-0">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
              </button>
            </div>
            <DocumentAttachList
              :files="item.files"
              @remove="(fIdx) => removeFileFromItem(item, fIdx)"
              @preview="openImagePreview"
            />
          </div>
          <button @click="addXuatTrungChuyenItem" type="button" class="w-full py-2.5 border border-dashed border-blue-400 text-blue-600 text-sm font-medium rounded-lg hover:bg-blue-50 transition-colors">
            + Thêm cặp Transfer Out & STO
          </button>
        </div>

        <!-- Nhập vỏ Fields -->
        <div v-if="driverNhapVo" class="space-y-4 bg-slate-50 p-4 rounded-xl border border-slate-200 mt-4">
          <label class="block text-xs font-semibold text-slate-600 uppercase">Chứng từ Nhập vỏ</label>
          <div v-for="(item, index) in nhapVoItems" :key="'vo'+index" class="pb-2 border-b border-slate-200/70 last:border-b-0 last:pb-0">
            <div class="flex items-center gap-2 relative group">
              <div class="flex-1 min-w-0">
                <input v-model="item.soShipment" type="text" class="w-full px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số Shipment">
              </div>
              <DocumentAttachButtons
                :is-mobile-or-tablet="isMobileOrTablet"
                :count="item.files.length"
                @files-selected="(files) => addFilesToItem(item, files)"
              />
              <button @click="removeNhapVoItem(index)" v-if="nhapVoItems.length > 1" type="button" class="text-red-500 hover:bg-red-100 p-2.5 rounded-lg transition-colors shrink-0">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
              </button>
            </div>
            <DocumentAttachList
              :files="item.files"
              @remove="(fIdx) => removeFileFromItem(item, fIdx)"
              @preview="openImagePreview"
            />
          </div>
          <button @click="addNhapVoItem" type="button" class="w-full py-2.5 border border-dashed border-blue-400 text-blue-600 text-sm font-medium rounded-lg hover:bg-blue-50 transition-colors">
            + Thêm Số Shipment Nhập vỏ
          </button>
        </div>

        <!-- Nhập hàng trả về Fields -->
        <div v-if="driverNhapHangTraVe" class="space-y-4 bg-slate-50 p-4 rounded-xl border border-slate-200 mt-4">
          <label class="block text-xs font-semibold text-slate-600 uppercase">Chứng từ Nhập hàng trả về</label>
          <div v-for="(item, index) in nhapHangTraVeItems" :key="'trave'+index" class="flex flex-col gap-2.5 relative group pb-2 border-b border-slate-200/70 last:border-b-0 last:pb-0">
            <div class="flex flex-col sm:flex-row gap-2.5">
              <div class="flex-1 flex items-center gap-2">
                <input v-model="item.soShipment" type="text" class="w-full min-w-0 px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Số Shipment">
                <DocumentAttachButtons
                  :is-mobile-or-tablet="isMobileOrTablet"
                  :count="item.files.length"
                  @files-selected="(files) => addFilesToItem(item, files)"
                />
              </div>
              <div class="flex-1 flex items-center gap-2">
                <select v-model="item.lyDoTraVe" class="w-full px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white">
                  <option value="" disabled selected>Chọn lý do</option>
                  <option value="Hàng đổi 1-1">Hàng đổi 1-1</option>
                  <option value="Thu hàng Lỗi">Thu hàng Lỗi</option>
                  <option value="Hàng xuất nhầm">Hàng xuất nhầm</option>
                </select>
                <button @click="removeNhapHangTraVeItem(index)" v-if="nhapHangTraVeItems.length > 1" type="button" class="text-red-500 hover:bg-red-100 p-2.5 rounded-lg transition-colors shrink-0">
                  <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" /></svg>
                </button>
              </div>
            </div>
            <div class="flex-1" v-if="item.lyDoTraVe === 'Hàng đổi 1-1' || item.lyDoTraVe === 'Thu hàng Lỗi'">
              <input v-model="item.maKhachHang" type="text" class="w-full px-3 py-2.5 text-sm border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none bg-white" placeholder="Mã khách hàng (Bắt buộc)">
            </div>
            <DocumentAttachList
              :files="item.files"
              @remove="(fIdx) => removeFileFromItem(item, fIdx)"
              @preview="openImagePreview"
            />
          </div>
          <button @click="addNhapHangTraVeItem" type="button" class="w-full py-2.5 border border-dashed border-blue-400 text-blue-600 text-sm font-medium rounded-lg hover:bg-blue-50 transition-colors">
            + Thêm Chứng từ trả về
          </button>
        </div>
        
        <div class="pt-4">
          <button @click="submitDangKy" class="w-full py-3.5 bg-blue-600 text-white rounded-xl hover:bg-blue-700 transition-colors shadow-md text-base font-bold flex justify-center items-center gap-2" :disabled="submitting">
            <span v-if="submitting" class="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></span>
            {{ submitting ? 'Đang xử lý...' : 'Hoàn tất Đăng ký' }}
          </button>
        </div>
      </div>
    </div>
    
    <!-- Modal -->
    <div v-if="showModal" class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 backdrop-blur-sm p-4">
      <div class="bg-white rounded-2xl shadow-xl w-full max-w-sm p-6 transform transition-all text-center">
        <div class="w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4"
             :class="{
               'bg-green-100 text-green-500': modalType === 'success',
               'bg-red-100 text-red-500': modalType === 'error'
             }">
          <svg v-if="modalType === 'success'" xmlns="http://www.w3.org/2000/svg" class="h-8 w-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
          </svg>
          <svg v-else xmlns="http://www.w3.org/2000/svg" class="h-8 w-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </div>
        <h3 class="text-lg font-bold text-slate-800 mb-2">{{ modalType === 'success' ? 'Thành công' : 'Lỗi' }}</h3>
        <p class="text-slate-600 mb-6 whitespace-pre-line">{{ modalMessage }}</p>
        <button @click="closeModal" class="w-full py-2.5 bg-slate-900 text-white rounded-xl hover:bg-slate-800 transition-colors font-semibold">
          Đóng
        </button>
      </div>
    </div>

    <!-- Image Preview Lightbox -->
    <div
      v-if="previewImage"
      @click.self="previewImage = null"
      class="fixed inset-0 bg-black/75 flex items-center justify-center z-50 p-4 backdrop-blur-sm"
    >
      <div class="relative max-w-3xl w-full bg-white rounded-2xl overflow-hidden shadow-2xl">
        <div class="flex items-center justify-between px-4 py-3 border-b border-slate-200">
          <p class="text-sm font-semibold text-slate-700 truncate pr-4">{{ previewImage.name }}</p>
          <button
            type="button"
            @click="previewImage = null"
            class="p-1.5 rounded-lg text-slate-500 hover:bg-slate-100 hover:text-slate-800"
            aria-label="Đóng xem ảnh"
          >
            <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>
        <div class="p-3 bg-slate-900 flex items-center justify-center max-h-[80vh] overflow-auto">
          <img :src="previewImage.previewUrl" :alt="previewImage.name" class="max-h-[75vh] max-w-full object-contain rounded">
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, onMounted, onBeforeUnmount } from 'vue'
import { useRouter } from 'vue-router'
import { useRuntimeConfig } from '#app'
import DocumentAttachButtons from '~/components/DocumentAttachButtons.vue'
import DocumentAttachList from '~/components/DocumentAttachList.vue'

definePageMeta({
  layout: 'driver'
})

const router = useRouter()
const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl

const sothe = ref('')
const loading = ref(true)
const submitting = ref(false)

const activeKhohangs = ref([])
const driverKhohangId = ref('')
const driverBienSo = ref('')
const driverLyDo = ref('')
const driverNhapTrungChuyen = ref(true)
const driverXuatKhachHang = ref(true)
const driverXuatTrungChuyen = ref(false)

watch(driverLyDo, (newVal) => {
  if (newVal === 'Nhập hàng') {
    if (!driverNhapTrungChuyen.value && !driverNhapHangTraVe.value && !driverNhapVo.value) {
      driverNhapTrungChuyen.value = true
    }
  } else if (newVal === 'Xuất hàng') {
    if (!driverXuatKhachHang.value && !driverXuatTrungChuyen.value) {
      driverXuatKhachHang.value = true
    }
  }
})

const isMobileOrTablet = ref(false)
const previewImage = ref(null)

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

const MAX_FILE_SIZE = 20 * 1024 * 1024 // 20 MB
const ALLOWED_EXTS = ['.jpg', '.jpeg', '.png', '.gif', '.webp', '.bmp', '.heic', '.heif', '.pdf']

const revokeItemFiles = (item) => {
  if (!item?.files) return
  for (const att of item.files) {
    if (att.previewUrl) URL.revokeObjectURL(att.previewUrl)
  }
}

const addFilesToItem = (item, fileList) => {
  const errors = []
  for (const file of fileList) {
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

    item.files.push({
      id: `${Date.now()}-${Math.random().toString(36).slice(2, 8)}`,
      file,
      name: file.name,
      size: file.size,
      isImage,
      previewUrl: isImage ? URL.createObjectURL(file) : null
    })
  }
  if (errors.length > 0) {
    openModal(errors.join('\n'), 'error')
  }
}

const removeFileFromItem = (item, fileIndex) => {
  const [removed] = item.files.splice(fileIndex, 1)
  if (removed?.previewUrl) {
    URL.revokeObjectURL(removed.previewUrl)
  }
}

const openImagePreview = (att) => {
  if (att?.isImage && att?.previewUrl) {
    previewImage.value = att
  }
}

const nhapHangItems = ref([{ soTransferOut: '', soSTO: '', files: [] }])
const addNhapHangItem = () => nhapHangItems.value.push({ soTransferOut: '', soSTO: '', files: [] })
const removeNhapHangItem = (index) => {
  revokeItemFiles(nhapHangItems.value[index])
  nhapHangItems.value.splice(index, 1)
}

const xuatHangItems = ref([{ soShipment: '', files: [] }])
const addXuatHangItem = () => xuatHangItems.value.push({ soShipment: '', files: [] })
const removeXuatHangItem = (index) => {
  revokeItemFiles(xuatHangItems.value[index])
  xuatHangItems.value.splice(index, 1)
}

const xuatTrungChuyenItems = ref([{ soTransferOut: '', soSTO: '', files: [] }])
const addXuatTrungChuyenItem = () => xuatTrungChuyenItems.value.push({ soTransferOut: '', soSTO: '', files: [] })
const removeXuatTrungChuyenItem = (index) => {
  revokeItemFiles(xuatTrungChuyenItems.value[index])
  xuatTrungChuyenItems.value.splice(index, 1)
}

const driverNhapVo = ref(false)
const nhapVoItems = ref([{ soShipment: '', files: [] }])
const addNhapVoItem = () => nhapVoItems.value.push({ soShipment: '', files: [] })
const removeNhapVoItem = (index) => {
  revokeItemFiles(nhapVoItems.value[index])
  nhapVoItems.value.splice(index, 1)
}

const driverNhapHangTraVe = ref(false)
const nhapHangTraVeItems = ref([{ soShipment: '', lyDoTraVe: '', maKhachHang: '', files: [] }])
const addNhapHangTraVeItem = () => nhapHangTraVeItems.value.push({ soShipment: '', lyDoTraVe: '', maKhachHang: '', files: [] })
const removeNhapHangTraVeItem = (index) => {
  revokeItemFiles(nhapHangTraVeItems.value[index])
  nhapHangTraVeItems.value.splice(index, 1)
}

const showModal = ref(false)
const modalMessage = ref('')
const modalType = ref('success')

const fetchActiveKhohangs = async () => {
  try {
    const res = await $fetch(`${apiBase}/Khohangs?onlyOpen=true`)
    activeKhohangs.value = res || []
  } catch (err) {
    console.error('Lỗi tải danh sách kho', err)
  }
}

onMounted(() => {
  if (process.client) {
    updateDeviceMode()
    window.addEventListener('resize', updateDeviceMode)
    sothe.value = localStorage.getItem('driver_sothe') || ''
    if (sothe.value) {
      fetchActiveKhohangs()
      loading.value = false
    } else {
      router.push('/')
    }
  }
})

onBeforeUnmount(() => {
  if (process.client) {
    window.removeEventListener('resize', updateDeviceMode)
  }
  ;[
    ...nhapHangItems.value,
    ...xuatHangItems.value,
    ...xuatTrungChuyenItems.value,
    ...nhapVoItems.value,
    ...nhapHangTraVeItems.value
  ].forEach(revokeItemFiles)
})

const openModal = (message, type) => {
  modalMessage.value = message
  modalType.value = type
  showModal.value = true
}

const closeModal = () => {
  showModal.value = false
  if (modalType.value === 'success') {
    localStorage.clear()
    router.push('/')
  }
}

const submitDangKy = async () => {
  if (!driverKhohangId.value) {
    openModal('Vui lòng chọn Kho hàng cần đăng ký.', 'error')
    return
  }
  if (!driverBienSo.value) {
    openModal('Vui lòng điền Biển số xe.', 'error')
    return
  }
  if (!driverLyDo.value) {
    openModal('Vui lòng chọn Lý do chính (Nhập hàng hoặc Xuất hàng).', 'error')
    return
  }

  let chungtusData = []
  const attachmentBatches = []

  const formatTransferSto = (item) => {
    const to = (item.soTransferOut || '').trim()
    const sto = (item.soSTO || '').trim()
    if (to && sto) return `${to} - ${sto}`
    return to || sto
  }

  if (driverLyDo.value === 'Nhập hàng') {
    if (driverNhapTrungChuyen.value) {
      const ntcItems = nhapHangItems.value.filter(item => item.soTransferOut || item.soSTO)
      const ntcData = ntcItems.map(item => ({
        soTransferOut: item.soTransferOut,
        soSTO: item.soSTO,
        lyDo: 'Nhập trung chuyển'
      }))
      chungtusData = [...chungtusData, ...ntcData]
      for (const item of ntcItems) {
        if (item.files?.length) {
          attachmentBatches.push({
            loaiChungTu: 'Nhập trung chuyển',
            soChungTu: formatTransferSto(item),
            files: item.files.map(f => f.file)
          })
        }
      }
    }
  } else if (driverLyDo.value === 'Xuất hàng') {
    if (driverXuatKhachHang.value) {
      const xkhItems = xuatHangItems.value.filter(item => item.soShipment)
      const xkhData = xkhItems.map(item => ({
        soShipment: item.soShipment,
        lyDo: 'Xuất khách hàng'
      }))
      chungtusData = [...chungtusData, ...xkhData]
      for (const item of xkhItems) {
        if (item.files?.length) {
          attachmentBatches.push({
            loaiChungTu: 'Xuất khách hàng',
            soChungTu: item.soShipment.trim(),
            files: item.files.map(f => f.file)
          })
        }
      }
    }
    if (driverXuatTrungChuyen.value) {
      const xtcItems = xuatTrungChuyenItems.value.filter(item => item.soTransferOut || item.soSTO)
      const xtcData = xtcItems.map(item => ({
        soTransferOut: item.soTransferOut,
        soSTO: item.soSTO,
        lyDo: 'Xuất trung chuyển'
      }))
      chungtusData = [...chungtusData, ...xtcData]
      for (const item of xtcItems) {
        if (item.files?.length) {
          attachmentBatches.push({
            loaiChungTu: 'Xuất trung chuyển',
            soChungTu: formatTransferSto(item),
            files: item.files.map(f => f.file)
          })
        }
      }
    }
  }

  if (chungtusData.length === 0 && !driverNhapVo.value && !driverNhapHangTraVe.value) {
    openModal('Vui lòng nhập ít nhất một số chứng từ trước khi đăng ký.', 'error')
    return
  }

  if (driverNhapVo.value) {
    const voItems = nhapVoItems.value.filter(item => item.soShipment)
    const voData = voItems.map(item => ({
      soShipment: item.soShipment,
      lyDo: 'Nhập vỏ'
    }))
    chungtusData = [...chungtusData, ...voData]
    for (const item of voItems) {
      if (item.files?.length) {
        attachmentBatches.push({
          loaiChungTu: 'Nhập vỏ',
          soChungTu: item.soShipment.trim(),
          files: item.files.map(f => f.file)
        })
      }
    }
  }

  if (driverNhapHangTraVe.value) {
    for (const item of nhapHangTraVeItems.value) {
      if (item.soShipment) {
        if (!item.lyDoTraVe) {
          openModal('Vui lòng chọn lý do cho Nhập hàng trả về.', 'error')
          return
        }
        if ((item.lyDoTraVe === 'Hàng đổi 1-1' || item.lyDoTraVe === 'Thu hàng Lỗi') && !item.maKhachHang) {
          openModal('Mã khách hàng là bắt buộc đối với lý do "Hàng đổi 1-1" và "Thu hàng Lỗi".', 'error')
          return
        }
        chungtusData.push({
          lyDo: 'Nhập hàng trả về',
          soShipment: item.soShipment,
          lyDoTraVe: item.lyDoTraVe,
          maKhachHang: item.maKhachHang
        })
        if (item.files?.length) {
          attachmentBatches.push({
            loaiChungTu: 'Nhập hàng trả về',
            soChungTu: item.soShipment.trim(),
            files: item.files.map(f => f.file)
          })
        }
      }
    }
  }

  if (chungtusData.length === 0) {
    openModal('Vui lòng điền đủ các chứng từ đã chọn.', 'error')
    return
  }

  try {
    submitting.value = true
    
    // 1. Đăng tài
    const dangTaiRes = await $fetch(`${apiBase}/DangTais/dangtai`, {
      method: 'POST',
      body: {
        sothe: sothe.value,
        khohangId: parseInt(driverKhohangId.value),
        lyDo: driverLyDo.value,
        bienSo: driverBienSo.value
      }
    })

    // 2. Chứng từ
    const chungTuRes = await $fetch(`${apiBase}/DangTais/submit-chungtu`, {
      method: 'POST',
      body: {
        sothe: sothe.value,
        chungTus: chungtusData
      }
    })

    // 3. Tải lên tài liệu đính kèm (nếu có)
    const danhsachxetrongkhoId = chungTuRes?.danhsachxetrongkhoId || dangTaiRes?.danhsachxetrongkhoId
    if (danhsachxetrongkhoId && attachmentBatches.length > 0) {
      const driverTen = localStorage.getItem('driver_ten') || ''
      const driverMaLx = localStorage.getItem('driver_maLx') || ''
      const userDinhKem = driverTen
        ? (driverMaLx ? `${driverTen} (${driverMaLx})` : driverTen)
        : sothe.value

      for (const batch of attachmentBatches) {
        const formData = new FormData()
        formData.append('danhsachxetrongkhoId', danhsachxetrongkhoId)
        formData.append('loaiChungTu', batch.loaiChungTu)
        formData.append('soChungTu', batch.soChungTu)
        formData.append('userDinhKem', userDinhKem)
        formData.append('loaiNguoiDinhKem', 'LaiXe')
        for (const file of batch.files) {
          formData.append('files', file)
        }

        await $fetch(`${apiBase}/TaiLieuDinhKems/upload`, {
          method: 'POST',
          body: formData
        })
      }
    }

    openModal('Đăng ký xe vào kho thành công! Xe đã được đưa vào bãi chờ.', 'success')
  } catch (err) {
    openModal(err.response?._data?.message || 'Có lỗi xảy ra khi lưu dữ liệu.', 'error')
  } finally {
    submitting.value = false
  }
}
</script>
