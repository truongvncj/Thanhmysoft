<template>
  <div class="flex flex-col h-full overflow-hidden">
    <!-- Report Header -->
    <div class="px-6 py-4 border-b border-slate-200 bg-slate-50 flex flex-wrap justify-between items-center gap-3 shrink-0">
      <div class="flex items-center gap-3">
        <button @click="$emit('close')" class="text-slate-400 hover:text-slate-600 p-2 hover:bg-slate-200 rounded-full transition-colors" title="Quay lại danh mục báo cáo">
          <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
        </button>
        <div>
          <h2 class="text-xl font-bold text-slate-800">DOD</h2>
          <p class="text-sm text-slate-500 mt-0.5">
            Kiểm soát hạn sử dụng Thành phẩm theo DOD Rules — Đánh dấu nhãn &amp; Lập đề xuất xử lý
            <span class="font-bold text-blue-600 ml-2" v-if="khohangName">Mã Kho: {{ khohangName }}</span>
          </p>
        </div>
      </div>

      <div class="flex flex-wrap items-center gap-2.5">
        <div class="flex items-center gap-2 bg-white border border-slate-300 rounded-lg px-3 py-1.5">
          <span class="text-xs font-semibold text-slate-500">Ngày tính DOD:</span>
          <input v-model="reportDate" @change="loadDodInventory" type="date" class="text-sm font-semibold text-slate-800 outline-none bg-transparent" />
        </div>
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Tìm mã hàng, tên SP, vị trí..."
          class="w-56 border border-slate-300 rounded-lg px-3 py-1.5 text-sm bg-white focus:ring-2 focus:ring-blue-500 outline-none"
        />
        <button @click="loadAllData" class="px-3.5 py-2 bg-white hover:bg-slate-100 text-slate-700 border border-slate-300 font-semibold rounded-lg text-sm transition-colors">
          Làm mới
        </button>
        <button @click="exportDodReportExcel" :disabled="filteredItems.length === 0" class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 disabled:opacity-50 disabled:cursor-not-allowed text-white font-bold rounded-lg text-sm shadow-sm flex items-center gap-1.5 transition-colors">
          <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
          Xuất Báo cáo DOD (Excel)
        </button>
      </div>
    </div>

    <!-- Body -->
    <div class="flex-1 overflow-y-auto p-5 bg-slate-50 flex flex-col gap-4">
      <!-- KPI Summary Cards matching configured DOD colors -->
      <div class="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3 shrink-0">
        <button
          @click="dodLevelFilter = 'ALL'"
          :class="dodLevelFilter === 'ALL' ? 'ring-2 ring-blue-600 shadow-md' : 'border-slate-200 hover:border-blue-300'"
          class="bg-white rounded-xl p-3.5 border text-left transition-all"
        >
          <div class="text-xs font-bold uppercase text-slate-500">Tất cả lô hàng</div>
          <div class="text-2xl font-extrabold text-slate-800 mt-1">{{ inventoryItems.length }}</div>
          <div class="text-xs text-slate-500 mt-0.5">{{ totalQtyAll.toLocaleString('vi-VN') }} đơn vị</div>
        </button>

        <button
          v-for="tier in kpiTiers"
          :key="tier.level"
          @click="dodLevelFilter = dodLevelFilter === tier.level ? 'ALL' : tier.level"
          :class="dodLevelFilter === tier.level ? 'ring-2 ring-slate-900 scale-[1.01] shadow-md' : 'opacity-95 hover:opacity-100'"
          class="rounded-xl p-3.5 border border-black/15 text-left transition-all shadow-sm"
          :style="{ backgroundColor: tier.bgColor, color: tier.textColor }"
        >
          <div class="text-xs font-extrabold uppercase truncate">{{ tier.title }}</div>
          <div class="text-2xl font-black mt-1">{{ tier.count }} <span class="text-xs font-semibold opacity-85">lô</span></div>
          <div class="text-xs font-semibold opacity-90 mt-0.5">{{ tier.totalQty.toLocaleString('vi-VN') }} đơn vị</div>
        </button>
      </div>

      <!-- Main Table Card -->
      <div class="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden flex flex-col flex-1 min-h-[420px]">
        <div class="px-5 pt-3 border-b border-slate-200 flex flex-wrap justify-between items-center gap-3 bg-slate-50 shrink-0">
          <div class="flex space-x-6">
            <button
              @click="activeView = 'inventory'"
              :class="activeView === 'inventory' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'"
              class="pb-3 px-1 text-sm flex items-center gap-2"
            >
              <span>Danh sách Lô hàng theo DOD</span>
              <span class="bg-blue-100 text-blue-700 text-xs font-bold px-2 py-0.5 rounded-full">{{ filteredItems.length }}</span>
            </button>
            <button
              @click="activeView = 'history'"
              :class="activeView === 'history' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'"
              class="pb-3 px-1 text-sm flex items-center gap-2"
            >
              <span>Lịch sử Đánh dấu &amp; Đề xuất</span>
              <span class="bg-amber-100 text-amber-800 text-xs font-bold px-2 py-0.5 rounded-full">{{ actionHistory.length }}</span>
            </button>
          </div>

          <!-- Selection Export Bar -->
          <div v-if="activeView === 'inventory' && selectedIds.length > 0" class="flex items-center gap-2 pb-2">
            <span class="text-xs font-bold text-blue-700 bg-blue-50 px-3 py-1.5 rounded-lg border border-blue-200">
              Đã chọn {{ selectedIds.length }} lô
            </span>
            <button @click="exportSelectedDodExcel" class="px-3.5 py-1.5 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-bold rounded-lg shadow-xs flex items-center gap-1.5 transition-colors">
              <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
              Xuất DOD excel
            </button>
            <button @click="selectedIds = []" class="px-2.5 py-1.5 bg-slate-200 hover:bg-slate-300 text-slate-700 text-xs font-semibold rounded-lg">
              Bỏ chọn
            </button>
          </div>
        </div>

        <!-- VIEW 1: LIVE DOD INVENTORY TABLE -->
        <div v-if="activeView === 'inventory'" class="flex-1 overflow-auto">
          <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
            <thead class="bg-slate-100 sticky top-0 z-10 text-xs uppercase text-slate-700 border-b border-slate-200">
              <tr>
                <th class="py-3 px-3 text-center border-r border-slate-200 w-10">
                  <input type="checkbox" :checked="allVisibleSelected" @change="toggleSelectAll" class="w-4 h-4 rounded cursor-pointer" />
                </th>
                <th class="py-3 px-3 font-bold border-r border-slate-200">Vị trí</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200">Mã hàng</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200">Tên sản phẩm</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-center">NSX / HSD</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-right">Còn lại</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-right">Tồn kho</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-center">Trạng thái D.O.D</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-center">Đánh dấu nhãn</th>
                <th class="py-3 px-3 font-bold">Đề xuất &amp; Trạng thái</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-if="loading">
                <td colspan="10" class="py-10 text-center text-slate-400">Đang tính toán DOD cho kho hàng...</td>
              </tr>
              <tr v-else-if="filteredItems.length === 0">
                <td colspan="10" class="py-10 text-center text-slate-400">Không có lô hàng nào phù hợp.</td>
              </tr>
              <tr v-else v-for="item in filteredItems" :key="item.tonKhoHienTaiId" @click="openActionModal(item)" class="hover:bg-blue-50/40 transition-colors cursor-pointer">
                <td class="py-2.5 px-3 text-center border-r border-slate-100" @click.stop>
                  <input type="checkbox" :value="item.tonKhoHienTaiId" v-model="selectedIds" class="w-4 h-4 rounded cursor-pointer" />
                </td>
                <td class="py-2.5 px-3 font-bold text-slate-800 border-r border-slate-100">{{ item.viTri }}</td>
                <td class="py-2.5 px-3 font-bold text-blue-700 border-r border-slate-100">{{ item.maHang }}</td>
                <td class="py-2.5 px-3 border-r border-slate-100 max-w-[260px]">
                  <div class="truncate font-medium text-slate-800" :title="item.tenSanPham || ''">{{ item.tenSanPham }}</div>
                  <div class="text-[11px] text-slate-400" v-if="item.packType || item.shelfLifeDays">
                    {{ [item.packType, item.packSize, item.shelfLifeDays ? `SL: ${item.shelfLifeDays} ngày` : ''].filter(Boolean).join(' • ') }}
                  </div>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-center text-xs">
                  <div class="text-slate-600">NSX: <span class="font-semibold text-slate-800">{{ formatDate(item.ngaySanXuat) }}</span></div>
                  <div class="text-slate-600">HSD: <span class="font-bold text-slate-900">{{ formatDate(item.hanSuDung) }}</span></div>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-right">
                  <div v-if="item.remainingDays !== null && item.remainingDays !== undefined">
                    <span class="font-bold" :class="item.remainingDays < 0 ? 'text-red-700' : (item.remainingDays <= 30 ? 'text-amber-700' : 'text-slate-800')">
                      {{ item.remainingDays }} ngày
                    </span>
                    <div class="text-[11px] text-slate-500">{{ item.remainingPercent }}%</div>
                  </div>
                  <span v-else class="text-slate-400 text-xs">-</span>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-right">
                  <div class="font-bold text-slate-900">{{ (item.tong || 0).toLocaleString('vi-VN') }} <span class="text-xs font-normal text-slate-500">{{ item.donViTinh || '' }}</span></div>
                  <div class="text-[11px] text-slate-500">
                    {{ item.soLuongPalletChan || 0 }} PL • {{ item.soThungLe || 0 }} lẻ
                  </div>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                  <span
                    class="inline-block px-2.5 py-1.5 rounded-lg text-xs font-extrabold shadow-sm border border-black/15"
                    :style="{ backgroundColor: item.bgColor, color: item.textColor }"
                  >
                    {{ item.trangThaiDOD }}
                  </span>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                  <div v-if="item.isMarked" class="inline-flex flex-col items-center">
                    <span class="px-2.5 py-1 rounded-full text-xs font-bold bg-emerald-100 text-emerald-800 border border-emerald-300">
                      ✓ Nhãn: {{ item.nhanDod || item.dodLevel }}
                    </span>
                    <span v-if="item.markedBy" class="text-[10px] text-slate-400 mt-0.5">{{ item.markedBy }}</span>
                  </div>
                  <span v-else class="text-xs text-slate-400 italic">Chưa đánh dấu</span>
                </td>
                <td class="py-2.5 px-3 max-w-[260px]">
                  <div class="flex items-center gap-1.5 mb-0.5">
                    <span :class="statusBadgeClass(item.trangThaiXuLy)" class="px-2 py-0.5 rounded-full text-[11px] font-bold">
                      {{ item.trangThaiXuLy }}
                    </span>
                    <span v-if="item.completedSteps?.length" class="text-[10px] text-slate-500">({{ item.completedSteps.length }} bước)</span>
                  </div>
                  <div v-if="item.loaiDeXuat || item.noiDungDeXuat" class="text-xs text-slate-700 truncate" :title="`${item.loaiDeXuat || ''} ${item.noiDungDeXuat || ''}`">
                    {{ item.loaiDeXuat }}<span v-if="item.loaiDeXuat && item.noiDungDeXuat"> — </span>{{ item.noiDungDeXuat }}
                  </div>
                  <div v-else class="text-xs text-slate-400 italic">Chưa có đề xuất</div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- VIEW 2: ACTION HISTORY -->
        <div v-else class="flex-1 overflow-auto">
          <table class="w-full text-left border-collapse text-sm whitespace-nowrap">
            <thead class="bg-slate-100 sticky top-0 z-10 text-xs uppercase text-slate-700 border-b border-slate-200">
              <tr>
                <th class="py-3 px-4 font-bold border-r border-slate-200">Thời gian cập nhật</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200">Vị trí</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200">Mã hàng / Tên SP</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-right">SL Tồn</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-center">Mức DOD</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-center">Nhãn DOD</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200">Đề xuất xử lý</th>
                <th class="py-3 px-3 font-bold border-r border-slate-200 text-center">Trạng thái</th>
                <th class="py-3 px-3 font-bold">Người thực hiện / Duyệt</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-if="actionHistory.length === 0">
                <td colspan="9" class="py-10 text-center text-slate-400">Chưa có lịch sử thao tác DOD nào cho kho này.</td>
              </tr>
              <tr v-for="h in actionHistory" :key="h.id" class="hover:bg-slate-50">
                <td class="py-2.5 px-4 border-r border-slate-100 text-xs text-slate-600">{{ formatDateTime(h.updatedAt) }}</td>
                <td class="py-2.5 px-3 border-r border-slate-100 font-bold">{{ h.viTri }}</td>
                <td class="py-2.5 px-3 border-r border-slate-100 max-w-[260px] truncate">
                  <span class="font-bold text-blue-700">{{ h.maHang }}</span> — {{ h.tenSanPham }}
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-right font-semibold">{{ (h.soLuongTon || 0).toLocaleString('vi-VN') }}</td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                  <span class="px-2 py-1 rounded text-xs font-bold border border-black/15" :style="getLevelStyle(h.dodLevel)">
                    {{ h.trangThaiDOD || h.dodLevel }}
                  </span>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                  <span v-if="h.isMarked" class="px-2 py-0.5 rounded-full text-xs font-bold bg-emerald-100 text-emerald-800">{{ h.nhanDod || 'Đã dán' }}</span>
                  <span v-else class="text-xs text-slate-400">-</span>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 max-w-[300px] truncate" :title="`${h.loaiDeXuat || ''} ${h.noiDungDeXuat || ''}`">
                  <div class="font-semibold text-slate-800">{{ h.loaiDeXuat || '-' }}</div>
                  <div class="text-xs text-slate-500 truncate">{{ h.noiDungDeXuat }}</div>
                </td>
                <td class="py-2.5 px-3 border-r border-slate-100 text-center">
                  <span :class="statusBadgeClass(h.trangThaiXuLy)" class="px-2.5 py-0.5 rounded-full text-xs font-bold">{{ h.trangThaiXuLy }}</span>
                </td>
                <td class="py-2.5 px-3 text-xs text-slate-600">
                  <div>TH: <b>{{ h.nguoiThucHien || '-' }}</b></div>
                  <div v-if="h.nguoiDuyet">Duyệt: <b>{{ h.nguoiDuyet }}</b></div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <!-- MODAL: SINGLE LOT DOD ACTION -->
    <div v-if="activeItem" class="fixed inset-0 bg-slate-900/50 backdrop-blur-xs z-50 flex items-center justify-center p-4">
      <div class="bg-white rounded-2xl shadow-2xl w-full max-w-3xl max-h-[92vh] flex flex-col overflow-hidden">
        <!-- Modal Header -->
        <div class="px-6 py-4 border-b border-slate-200 flex justify-between items-center" :style="{ backgroundColor: activeItem.bgColor, color: activeItem.textColor }">
          <div>
            <div class="text-xs font-bold uppercase opacity-90">Thao tác đánh dấu &amp; Đề xuất DOD</div>
            <h3 class="text-lg font-extrabold mt-0.5">{{ activeItem.trangThaiDOD }}</h3>
          </div>
          <button @click="activeItem = null" class="p-1.5 rounded-lg bg-black/15 hover:bg-black/25 transition-colors">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path></svg>
          </button>
        </div>

        <div class="p-6 overflow-y-auto space-y-5 flex-1">
          <!-- Lot Info Card -->
          <div class="grid grid-cols-2 sm:grid-cols-4 gap-3 bg-slate-50 p-4 rounded-xl border border-slate-200 text-sm">
            <div>
              <div class="text-xs text-slate-500">Vị trí / Mã hàng</div>
              <div class="font-bold text-slate-900">{{ activeItem.viTri }} • {{ activeItem.maHang }}</div>
            </div>
            <div class="col-span-2">
              <div class="text-xs text-slate-500">Tên sản phẩm</div>
              <div class="font-bold text-slate-900">{{ activeItem.tenSanPham }}</div>
            </div>
            <div>
              <div class="text-xs text-slate-500">Tồn kho</div>
              <div class="font-bold text-blue-700">{{ (activeItem.tong || 0).toLocaleString('vi-VN') }} {{ activeItem.donViTinh || '' }}</div>
            </div>
            <div>
              <div class="text-xs text-slate-500">Ngày sản xuất</div>
              <div class="font-semibold">{{ formatDate(activeItem.ngaySanXuat) }}</div>
            </div>
            <div>
              <div class="text-xs text-slate-500">Hạn sử dụng</div>
              <div class="font-bold">{{ formatDate(activeItem.hanSuDung) }}</div>
            </div>
            <div>
              <div class="text-xs text-slate-500">Tuổi / Còn lại</div>
              <div class="font-semibold">{{ activeItem.ageDays ?? '-' }} ngày / {{ activeItem.remainingDays ?? '-' }} ngày ({{ activeItem.remainingPercent ?? '-' }}%)</div>
            </div>
            <div>
              <div class="text-xs text-slate-500">Quy chuẩn áp dụng</div>
              <div class="font-semibold text-xs text-slate-700">{{ activeItem.matchedRuleScope }} (SL {{ activeItem.shelfLifeDays || '-' }}d)</div>
            </div>
          </div>

          <!-- DOD Cutoff Dates Timeline -->
          <div class="grid grid-cols-4 gap-2 text-center text-xs">
            <div class="p-2 rounded-lg border border-black/10 font-bold" :style="getLevelStyle('NORMAL')">
              <div>Normal (&le;{{ activeItem.normalDays }}d)</div>
              <div class="mt-0.5">{{ formatDate(activeItem.normalCutoffDate) }}</div>
            </div>
            <div class="p-2 rounded-lg border border-black/10 font-bold" :style="getLevelStyle('FOCUS')">
              <div>Focus (&le;{{ activeItem.focusDays }}d)</div>
              <div class="mt-0.5">{{ formatDate(activeItem.focusCutoffDate) }}</div>
            </div>
            <div class="p-2 rounded-lg border border-black/10 font-bold" :style="getLevelStyle('CLEARANCE')">
              <div>Clearance (&le;{{ activeItem.clearanceDays }}d)</div>
              <div class="mt-0.5">{{ formatDate(activeItem.clearanceCutoffDate) }}</div>
            </div>
            <div class="p-2 rounded-lg border border-black/10 font-bold" :style="getLevelStyle('DISPOSAL')">
              <div>Disposal (&le;{{ activeItem.disposalDays }}d)</div>
              <div class="mt-0.5">{{ formatDate(activeItem.disposalCutoffDate) }}</div>
            </div>
          </div>

          <!-- Checklist from Action with DOD -->
          <div class="bg-blue-50/60 border border-blue-200 rounded-xl p-4 space-y-2.5">
            <div class="font-bold text-sm text-blue-900">Các bước hành động theo quy chuẩn Action with DOD:</div>
            <label
              v-for="(step, idx) in activeItem.recommendedActions"
              :key="idx"
              class="flex items-start gap-2.5 text-sm text-slate-800 cursor-pointer hover:bg-white/70 p-1.5 rounded-lg"
            >
              <input type="checkbox" :value="step" v-model="actionForm.completedSteps" class="mt-0.5 w-4 h-4 text-blue-600 rounded cursor-pointer" />
              <span class="leading-snug">{{ step }}</span>
            </label>
          </div>

          <!-- Step 1: Đánh dấu / Dán nhãn DOD -->
          <div class="border border-slate-200 rounded-xl p-4 space-y-3">
            <div class="flex flex-wrap items-center justify-between gap-3">
              <label class="flex items-center gap-2.5 cursor-pointer font-bold text-slate-800">
                <input type="checkbox" v-model="actionForm.isMarked" class="w-5 h-5 text-emerald-600 rounded cursor-pointer" />
                <span>Đánh dấu sản phẩm / Đã dán nhãn DOD tại kho</span>
              </label>
              <div v-if="actionForm.isMarked" class="flex items-center gap-2">
                <span class="text-xs font-semibold text-slate-600">Loại nhãn:</span>
                <select v-model="actionForm.nhanDod" class="border border-slate-300 rounded-lg px-3 py-1.5 text-sm font-bold bg-white">
                  <option value="Normal">Normal</option>
                  <option value="Focus">Focus</option>
                  <option value="Clearance">Clearance</option>
                  <option value="Disposal">Disposal</option>
                  <option value="Write Off">Write Off</option>
                </select>
              </div>
            </div>
          </div>

          <!-- Step 2: Đề xuất xử lý -->
          <div class="border border-slate-200 rounded-xl p-4 space-y-3">
            <div class="font-bold text-slate-800 text-sm">Đề xuất xử lý hàng tồn (Proposal)</div>
            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Loại đề xuất</label>
              <select v-model="actionForm.loaiDeXuat" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm bg-white focus:ring-2 focus:ring-blue-500 outline-none">
                <option value="">-- Chọn loại đề xuất --</option>
                <option v-for="opt in activeProposalOptions" :key="opt" :value="opt">{{ opt }}</option>
                <option value="Đề xuất khác">Đề xuất khác</option>
              </select>
            </div>
            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Nội dung đề xuất chi tiết</label>
              <textarea v-model="actionForm.noiDungDeXuat" rows="3" placeholder="Nhập chi tiết đề xuất gửi SCM / Sales / QA / Plant Director / Hủy hàng..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"></textarea>
            </div>
          </div>

          <!-- Step 3: Trạng thái & Người thực hiện -->
          <div class="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Trạng thái xử lý</label>
              <select v-model="actionForm.trangThaiXuLy" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm bg-white">
                <option value="Chờ xử lý">Chờ xử lý</option>
                <option value="Đã đánh dấu">Đã đánh dấu</option>
                <option value="Đã đề xuất">Đã đề xuất</option>
                <option value="Đã duyệt">Đã duyệt</option>
                <option value="Hoàn tất">Hoàn tất</option>
              </select>
            </div>
            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Người thực hiện</label>
              <input v-model="actionForm.nguoiThucHien" type="text" placeholder="Tên Trưởng kho / Nhân viên" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm" />
            </div>
            <div>
              <label class="block text-xs font-semibold text-slate-600 mb-1">Người duyệt (nếu có)</label>
              <input v-model="actionForm.nguoiDuyet" type="text" placeholder="QA / SCM / Plant Director" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm" />
            </div>
          </div>

          <div>
            <label class="block text-xs font-semibold text-slate-600 mb-1">Ghi chú bổ sung</label>
            <input v-model="actionForm.ghiChu" type="text" placeholder="Ghi chú thêm..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm" />
          </div>
        </div>

        <div class="px-6 py-4 border-t border-slate-200 bg-slate-50 flex justify-end gap-3">
          <button @click="activeItem = null" class="px-5 py-2 rounded-xl border border-slate-300 bg-white hover:bg-slate-100 text-slate-700 font-semibold text-sm">
            Đóng
          </button>
          <button @click="saveAction" :disabled="savingAction" class="px-6 py-2 rounded-xl bg-blue-600 hover:bg-blue-700 text-white font-bold text-sm shadow-sm disabled:opacity-50">
            {{ savingAction ? 'Đang lưu...' : 'Lưu thao tác DOD' }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue'

const props = defineProps({
  khohangId: { type: [Number, String], default: null },
  khohangName: { type: String, default: '' },
  operatorName: { type: String, default: '' }
})

defineEmits(['close'])

const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl

const reportDate = ref(new Date().toISOString().slice(0, 10))
const dodLevelFilter = ref('ALL')
const searchQuery = ref('')
const activeView = ref('inventory')

const inventoryItems = ref([])
const actionHistory = ref([])
const dodDefinitions = ref([])
const loading = ref(false)
const savingAction = ref(false)

const selectedIds = ref([])
const activeItem = ref(null)

const actionForm = ref({
  isMarked: false,
  nhanDod: '',
  completedSteps: [],
  loaiDeXuat: '',
  noiDungDeXuat: '',
  trangThaiXuLy: 'Chờ xử lý',
  nguoiThucHien: '',
  nguoiDuyet: '',
  ghiChu: ''
})

const totalQtyAll = computed(() => inventoryItems.value.reduce((s, i) => s + (Number(i.tong) || 0), 0))

const kpiTiers = computed(() => {
  const defaultSpecs = [
    { level: 'WRITE_OFF', title: 'Write Off / Hết hạn', bgColor: '#7F1D1D', textColor: '#FFFFFF' },
    { level: 'DISPOSAL', title: 'Disposal / Hủy hàng', bgColor: '#FF0000', textColor: '#FFFFFF' },
    { level: 'CLEARANCE', title: 'Clearance / Giải phóng', bgColor: '#FFFF00', textColor: '#000000' },
    { level: 'FOCUS', title: 'Focus / Chú trọng', bgColor: '#92D050', textColor: '#000000' },
    { level: 'NORMAL', title: 'Normal / Bình thường', bgColor: '#00B050', textColor: '#FFFFFF' }
  ]
  const specs = dodDefinitions.value.length > 0
    ? [...dodDefinitions.value].reverse().map(d => ({
        level: d.level,
        title: d.label,
        bgColor: d.bgColor,
        textColor: d.textColor
      }))
    : defaultSpecs
  return specs.map(s => {
    const matched = inventoryItems.value.filter(i => i.dodLevel === s.level)
    return {
      ...s,
      count: matched.length,
      totalQty: matched.reduce((sum, x) => sum + (Number(x.tong) || 0), 0)
    }
  })
})

const filteredItems = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  return inventoryItems.value.filter(item => {
    if (dodLevelFilter.value !== 'ALL' && item.dodLevel !== dodLevelFilter.value) return false
    if (!q) return true
    return (
      (item.viTri && item.viTri.toLowerCase().includes(q)) ||
      (item.maHang && item.maHang.toLowerCase().includes(q)) ||
      (item.tenSanPham && item.tenSanPham.toLowerCase().includes(q))
    )
  })
})

const allVisibleSelected = computed(() => {
  if (filteredItems.value.length === 0) return false
  return filteredItems.value.every(i => selectedIds.value.includes(i.tonKhoHienTaiId))
})

const activeProposalOptions = computed(() => {
  if (!activeItem.value) return []
  const def = dodDefinitions.value.find(d => d.level === activeItem.value.dodLevel)
  return def?.proposalOptions || []
})

const toggleSelectAll = (e) => {
  if (e.target.checked) {
    selectedIds.value = filteredItems.value.map(i => i.tonKhoHienTaiId)
  } else {
    selectedIds.value = []
  }
}

const formatDate = (d) => {
  if (!d) return '-'
  const dt = new Date(d)
  if (isNaN(dt.getTime())) return '-'
  return dt.toLocaleDateString('vi-VN')
}

const formatDateTime = (d) => {
  if (!d) return '-'
  const dt = new Date(d)
  if (isNaN(dt.getTime())) return '-'
  return dt.toLocaleString('vi-VN')
}

const getLevelStyle = (level) => {
  const found = dodDefinitions.value.find(d => d.level?.toUpperCase() === (level || '').toUpperCase())
  if (found) {
    return { backgroundColor: found.bgColor, color: found.textColor }
  }
  const map = {
    NORMAL: { backgroundColor: '#00B050', color: '#FFFFFF' },
    FOCUS: { backgroundColor: '#92D050', color: '#000000' },
    CLEARANCE: { backgroundColor: '#FFFF00', color: '#000000' },
    DISPOSAL: { backgroundColor: '#FF0000', color: '#FFFFFF' },
    WRITE_OFF: { backgroundColor: '#7F1D1D', color: '#FFFFFF' }
  }
  return map[level] || { backgroundColor: '#E2E8F0', color: '#475569' }
}

const statusBadgeClass = (st) => {
  switch (st) {
    case 'Hoàn tất': return 'bg-emerald-100 text-emerald-800'
    case 'Đã duyệt': return 'bg-blue-100 text-blue-800'
    case 'Đã đề xuất': return 'bg-amber-100 text-amber-800'
    case 'Đã đánh dấu': return 'bg-cyan-100 text-cyan-800'
    default: return 'bg-slate-100 text-slate-600'
  }
}

const fetchMetadata = async () => {
  try {
    const res = await fetch(`${apiBase}/DodRules/Metadata`)
    if (res.ok) dodDefinitions.value = await res.json()
  } catch (err) {
    console.error('Lỗi tải DOD Metadata:', err)
  }
}

const loadDodInventory = async () => {
  if (!props.khohangId) return
  loading.value = true
  selectedIds.value = []
  try {
    const params = new URLSearchParams({
      reportDate: reportDate.value,
      loaiHang: 'Thành phẩm'
    })
    const res = await fetch(`${apiBase}/DodActions/Inventory/${props.khohangId}?${params.toString()}`)
    if (res.ok) {
      inventoryItems.value = await res.json()
    }
  } catch (err) {
    console.error('Lỗi tải dữ liệu DOD kho:', err)
  } finally {
    loading.value = false
  }
}

const loadActionHistory = async () => {
  if (!props.khohangId) return
  try {
    const res = await fetch(`${apiBase}/DodActions/History/${props.khohangId}`)
    if (res.ok) actionHistory.value = await res.json()
  } catch (err) {
    console.error('Lỗi tải lịch sử DOD:', err)
  }
}

const loadAllData = async () => {
  await Promise.all([loadDodInventory(), loadActionHistory()])
}

const openActionModal = (item) => {
  activeItem.value = item
  const def = dodDefinitions.value.find(d => d.level === item.dodLevel)
  actionForm.value = {
    isMarked: item.isMarked || false,
    nhanDod: item.nhanDod || def?.defaultLabelText || 'Clearance',
    completedSteps: Array.isArray(item.completedSteps) ? [...item.completedSteps] : [],
    loaiDeXuat: item.loaiDeXuat || '',
    noiDungDeXuat: item.noiDungDeXuat || '',
    trangThaiXuLy: item.trangThaiXuLy || 'Chờ xử lý',
    nguoiThucHien: item.nguoiThucHien || props.operatorName || '',
    nguoiDuyet: item.nguoiDuyet || '',
    ghiChu: item.ghiChuAction || ''
  }
}

const saveAction = async () => {
  if (!activeItem.value) return
  savingAction.value = true
  try {
    const payload = {
      id: activeItem.value.dodActionId,
      tonKhoHienTaiId: activeItem.value.tonKhoHienTaiId,
      khohangId: activeItem.value.khohangId,
      viTri: activeItem.value.viTri,
      maHang: activeItem.value.maHang,
      tenSanPham: activeItem.value.tenSanPham,
      ngaySanXuat: activeItem.value.ngaySanXuat,
      hanSuDung: activeItem.value.hanSuDung,
      soLuongTon: activeItem.value.tong || 0,
      soPalletChan: activeItem.value.soLuongPalletChan,
      soThungLe: activeItem.value.soThungLe,
      dodLevel: activeItem.value.dodLevel,
      trangThaiDOD: activeItem.value.trangThaiDOD,
      ...actionForm.value
    }

    const res = await fetch(`${apiBase}/DodActions/Upsert`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    })

    if (!res.ok) {
      alert('Không thể lưu thao tác DOD!')
      return
    }

    activeItem.value = null
    await loadAllData()
  } catch (err) {
    console.error('Lỗi lưu thao tác DOD:', err)
    alert('Lỗi kết nối máy chủ!')
  } finally {
    savingAction.value = false
  }
}

const exportSelectedDodExcel = async () => {
  const selectedRows = filteredItems.value.filter(i => selectedIds.value.includes(i.tonKhoHienTaiId))
  if (selectedRows.length === 0) return
  await buildAndDownloadDodExcel(selectedRows, `BaoCao_DOD_DaChon_${reportDate.value}.xlsx`)
}

const exportDodReportExcel = async () => {
  if (filteredItems.value.length === 0) return
  await buildAndDownloadDodExcel(filteredItems.value, `BaoCao_DOD_${reportDate.value}.xlsx`)
}

const buildAndDownloadDodExcel = async (itemsToExport, fileName) => {
  if (!itemsToExport || itemsToExport.length === 0) return
  try {
    const ExcelJSModule = await import('exceljs')
    const ExcelJS = ExcelJSModule.default || ExcelJSModule
    const wb = new ExcelJS.Workbook()
    const ws = wb.addWorksheet('DOD_Report')

    ws.columns = [
      { width: 28 }, // A: TRẠNG THÁI D.O.D
      { width: 12 }, // B: VỊ TRÍ
      { width: 12 }, // C: MÃ HÀNG
      { width: 38 }, // D: TÊN SẢN PHẨM
      { width: 13 }, // E: NSX
      { width: 13 }, // F: HSD
      { width: 12 }, // G: CÒN LẠI (NGÀY)
      { width: 12 }, // H: % HSD CÒN LẠI
      { width: 10 }, // I: PL CHẴN
      { width: 10 }, // J: THÙNG LẺ
      { width: 12 }, // K: TỔNG
      { width: 15 }, // L: ĐÁNH DẤU NHÃN
      { width: 28 }, // M: LOẠI ĐỀ XUẤT
      { width: 34 }, // N: NỘI DUNG ĐỀ XUẤT
      { width: 16 }  // O: TRẠNG THÁI XỬ LÝ
    ]

    const thinBorder = {
      top: { style: 'thin', color: { argb: 'FF000000' } },
      left: { style: 'thin', color: { argb: 'FF000000' } },
      bottom: { style: 'thin', color: { argb: 'FF000000' } },
      right: { style: 'thin', color: { argb: 'FF000000' } }
    }

    ws.mergeCells('A1:O1')
    const titleCell = ws.getCell('A1')
    titleCell.value = `BÁO CÁO D.O.D & ĐỀ XUẤT XỬ LÝ HÀNG TỒN (${props.khohangName || ''}) - NGÀY ${reportDate.value}`
    titleCell.font = { name: 'Calibri', size: 14, bold: true }
    titleCell.alignment = { vertical: 'middle', horizontal: 'center' }
    ws.getRow(1).height = 30

    const headers = [
      'TRẠNG THÁI D.O.D', 'VỊ TRÍ', 'MÃ HÀNG', 'TÊN SẢN PHẨM', 'NGÀY SX', 'HẠN SỬ DỤNG',
      'CÒN LẠI (NGÀY)', '% HSD CÒN LẠI', 'PL CHẴN', 'THÙNG LẺ', 'TỔNG',
      'NHÃN DOD', 'LOẠI ĐỀ XUẤT', 'NỘI DUNG ĐỀ XUẤT', 'TRẠNG THÁI XỬ LÝ'
    ]
    ws.getRow(3).height = 28
    headers.forEach((h, i) => {
      const c = ws.getCell(3, i + 1)
      c.value = h
      c.font = { name: 'Calibri', size: 10, bold: true, color: { argb: 'FF000000' } }
      c.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FF9BC2E6' } }
      c.alignment = { vertical: 'middle', horizontal: 'center', wrapText: true }
      c.border = thinBorder
    })

    itemsToExport.forEach((item, idx) => {
      const rowNum = 4 + idx
      ws.getRow(rowNum).height = 22
      const vals = [
        item.trangThaiDOD,
        item.viTri || '',
        item.maHang || '',
        item.tenSanPham || '',
        item.ngaySanXuat ? formatDate(item.ngaySanXuat) : '',
        item.hanSuDung ? formatDate(item.hanSuDung) : '',
        item.remainingDays ?? '',
        item.remainingPercent !== null && item.remainingPercent !== undefined ? `${item.remainingPercent}%` : '',
        item.soLuongPalletChan || 0,
        item.soThungLe || 0,
        item.tong || 0,
        item.isMarked ? `Đã dán (${item.nhanDod || item.dodLevel})` : 'Chưa',
        item.loaiDeXuat || '',
        item.noiDungDeXuat || '',
        item.trangThaiXuLy || 'Chờ xử lý'
      ]

      vals.forEach((v, cIdx) => {
        const cell = ws.getCell(rowNum, cIdx + 1)
        cell.value = v
        cell.border = thinBorder
        cell.font = { name: 'Calibri', size: 10, color: { argb: 'FF000000' } }
        cell.alignment = { vertical: 'middle', horizontal: cIdx >= 6 && cIdx <= 10 ? 'right' : 'left' }
        if (cIdx === 0) {
          const bgHex = (item.bgColor || '#E2E8F0').replace('#', '').toUpperCase()
          const fgHex = (item.textColor || '#000000').replace('#', '').toUpperCase()
          cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: `FF${bgHex}` } }
          cell.font = { name: 'Calibri', size: 10, bold: true, color: { argb: `FF${fgHex}` } }
          cell.alignment = { vertical: 'middle', horizontal: 'left', indent: 1 }
        }
      })
    })

    const buffer = await wb.xlsx.writeBuffer()
    const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = fileName
    document.body.appendChild(a)
    a.click()
    document.body.removeChild(a)
    URL.revokeObjectURL(url)
  } catch (err) {
    console.error('Lỗi xuất Excel DOD:', err)
    alert('Lỗi khi xuất file Excel DOD!')
  }
}

watch(() => props.khohangId, async (newId) => {
  if (newId) await loadAllData()
})

onMounted(async () => {
  await fetchMetadata()
  if (props.khohangId) {
    await loadAllData()
  }
})
</script>
