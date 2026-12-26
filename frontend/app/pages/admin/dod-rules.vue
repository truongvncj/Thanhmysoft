<template>
  <div class="min-h-screen bg-slate-50 flex flex-col">
    <!-- Header -->
    <header class="bg-blue-700 text-white shadow-md px-6 py-4 flex flex-wrap justify-between items-center gap-3 sticky top-0 z-20">
      <div class="flex items-center gap-3">
        <NuxtLink to="/admin" class="p-2 hover:bg-blue-600 rounded-lg transition-colors" title="Quay lại Admin">
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
        </NuxtLink>
        <div>
          <h1 class="text-xl font-bold tracking-tight">Quản lý Quy chuẩn DOD (DOD Rules)</h1>
          <p class="text-xs text-blue-100 mt-0.5">Bảng nhóm DOD Rules theo Pack type, Pack size và các mốc ngày — gán trực tiếp cho từng sản phẩm</p>
        </div>
      </div>
      <div class="flex items-center gap-2">
        <NuxtLink to="/admin/sanpham" class="px-3.5 py-2 rounded-xl bg-white/15 hover:bg-white/25 text-white font-semibold text-sm flex items-center gap-1.5 transition-colors">
          Gán DOD cho Sản phẩm
        </NuxtLink>
      </div>
    </header>

    <div class="flex-1 p-6 max-w-[1600px] mx-auto w-full flex flex-col gap-6">
      <!-- Tabs & Actions Bar -->
      <div class="bg-white rounded-2xl shadow-sm border border-slate-200 px-5 pt-3 flex flex-wrap justify-between items-center gap-4">
        <div class="flex space-x-6 overflow-x-auto">
          <button
            @click="activeTab = 'RULES'"
            :class="activeTab === 'RULES' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'"
            class="py-3 px-2 whitespace-nowrap flex items-center gap-2 transition-colors"
          >
            <span>Bảng Quy chuẩn DOD (DOD Rules)</span>
            <span class="bg-blue-100 text-blue-700 text-xs py-0.5 px-2 rounded-full font-bold">{{ rules.length }}</span>
          </button>
          <button
            @click="activeTab = 'ACTION_REF'"
            :class="activeTab === 'ACTION_REF' ? 'border-b-2 border-blue-600 text-blue-600 font-bold' : 'text-slate-500 font-medium hover:text-slate-700'"
            class="py-3 px-2 whitespace-nowrap flex items-center gap-2 transition-colors"
          >
            <span>Quy định Màu sắc &amp; Hành động (Action with DOD)</span>
            <span class="bg-amber-100 text-amber-800 text-xs py-0.5 px-2 rounded-full font-bold">{{ dodDefinitions.length }}</span>
          </button>
        </div>

        <div class="flex flex-wrap items-center gap-2 pb-2" v-if="activeTab === 'RULES'">
          <button @click="seedDefaults" :disabled="seeding" class="px-3 py-1.5 rounded-full text-xs font-semibold bg-amber-50 text-amber-700 hover:bg-amber-100 border border-amber-200 transition-colors flex items-center gap-1.5 disabled:opacity-50">
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"></path></svg>
            {{ seeding ? 'Đang nạp...' : 'Nạp chuẩn mặc định (36 nhóm)' }}
          </button>
          <button @click="exportExcel" class="px-3 py-1.5 rounded-full text-xs font-semibold bg-emerald-50 text-emerald-700 hover:bg-emerald-100 border border-emerald-200 transition-colors flex items-center gap-1.5">
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path></svg>
            Kết xuất Excel
          </button>
          <button @click="triggerUpload" class="px-3 py-1.5 rounded-full text-xs font-semibold bg-blue-50 text-blue-700 hover:bg-blue-100 border border-blue-200 transition-colors flex items-center gap-1.5">
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12"></path></svg>
            Upload Excel
          </button>
          <input ref="fileInput" type="file" accept=".xlsx,.xls" @change="handleFileUpload" class="hidden" />
        </div>
        <div class="flex flex-wrap items-center gap-2 pb-2" v-if="activeTab === 'ACTION_REF'">
          <button @click="seedDefaultStatusConfigs" :disabled="seedingStatus" class="px-3 py-1.5 rounded-full text-xs font-semibold bg-amber-50 text-amber-700 hover:bg-amber-100 border border-amber-200 transition-colors flex items-center gap-1.5 disabled:opacity-50">
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15"></path></svg>
            {{ seedingStatus ? 'Đang khôi phục...' : 'Khôi phục màu & hành động mặc định' }}
          </button>
        </div>
      </div>

      <!-- TAB 2: ACTION WITH DOD CRUD + COLOR PICKER -->
      <div v-if="activeTab === 'ACTION_REF'" class="flex flex-col gap-6">
        <!-- Add / Edit Form -->
        <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
          <div class="px-5 py-3.5 border-b border-slate-100 bg-slate-50 flex justify-between items-center">
            <h2 class="font-bold text-slate-800">
              {{ editingStatusId ? 'Cập nhật Quy định Màu sắc & Hành động' : 'Thêm Quy định Màu sắc & Hành động mới' }}
            </h2>
            <button v-if="editingStatusId" @click="resetStatusForm" class="text-xs bg-slate-200 hover:bg-slate-300 text-slate-700 font-semibold px-3 py-1 rounded-lg">
              Hủy sửa
            </button>
          </div>

          <form @submit.prevent="saveStatusConfig" class="p-5 space-y-4">
            <div class="grid grid-cols-1 md:grid-cols-12 gap-4 items-end">
              <div class="md:col-span-4">
                <label class="block text-xs font-semibold text-slate-600 mb-1">Tên hiển thị mức DOD <span class="text-red-500">*</span></label>
                <input v-model="statusForm.label" required type="text" placeholder="VD: Clearance / Giải phóng hàng tồn" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div class="md:col-span-3">
                <label class="block text-xs font-semibold text-slate-600 mb-1">Mã mức (Level Code)</label>
                <input v-model="statusForm.levelCode" type="text" placeholder="VD: NORMAL, FOCUS, CUSTOM..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm font-mono uppercase focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div class="md:col-span-2">
                <label class="block text-xs font-semibold text-slate-600 mb-1">Thứ tự</label>
                <input v-model.number="statusForm.displayOrder" type="number" min="1" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div class="md:col-span-3">
                <label class="block text-xs font-semibold text-slate-600 mb-1">Xem trước màu hiển thị</label>
                <div
                  class="w-full py-2 pr-3 rounded-lg font-bold text-sm border border-black/15 shadow-xs truncate"
                  :style="{ backgroundColor: statusForm.bgColor, color: statusForm.textColor, paddingLeft: '2ch' }"
                >
                  {{ statusForm.label || 'Normal / Bình thường' }}
                </div>
              </div>
            </div>

            <!-- Color Pickers Row -->
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4 bg-slate-50 p-4 rounded-xl border border-slate-200">
              <div>
                <label class="block text-xs font-semibold text-slate-700 mb-2">Màu nền (click vào ô màu để mở bảng màu)</label>
                <div class="flex flex-wrap items-center gap-3">
                  <label class="relative inline-flex items-center gap-2.5 px-3 py-1.5 bg-white border border-slate-300 rounded-xl cursor-pointer hover:border-blue-500 shadow-xs transition-colors">
                    <input
                      v-model="statusForm.bgColor"
                      type="color"
                      class="w-8 h-8 rounded cursor-pointer border-0 bg-transparent p-0"
                    />
                    <span class="font-mono text-sm font-bold text-slate-700 uppercase">{{ statusForm.bgColor }}</span>
                  </label>
                  <div class="flex items-center gap-1.5">
                    <button
                      v-for="preset in bgColorPresets"
                      :key="preset.color"
                      type="button"
                      @click="applyBgPreset(preset)"
                      :title="preset.name"
                      class="w-7 h-7 rounded-lg border border-black/20 shadow-xs hover:scale-110 transition-transform"
                      :style="{ backgroundColor: preset.color }"
                    ></button>
                  </div>
                </div>
              </div>

              <div>
                <label class="block text-xs font-semibold text-slate-700 mb-2">Màu chữ (click vào ô màu để mở bảng màu)</label>
                <div class="flex flex-wrap items-center gap-3">
                  <label class="relative inline-flex items-center gap-2.5 px-3 py-1.5 bg-white border border-slate-300 rounded-xl cursor-pointer hover:border-blue-500 shadow-xs transition-colors">
                    <input
                      v-model="statusForm.textColor"
                      type="color"
                      class="w-8 h-8 rounded cursor-pointer border-0 bg-transparent p-0"
                    />
                    <span class="font-mono text-sm font-bold text-slate-700 uppercase">{{ statusForm.textColor }}</span>
                  </label>
                  <div class="flex items-center gap-1.5">
                    <button type="button" @click="statusForm.textColor = '#FFFFFF'" class="px-2.5 py-1 text-xs font-bold rounded-lg bg-slate-800 text-white hover:bg-slate-700">Chữ Trắng</button>
                    <button type="button" @click="statusForm.textColor = '#000000'" class="px-2.5 py-1 text-xs font-bold rounded-lg bg-white text-black border border-slate-300 hover:bg-slate-100">Chữ Đen</button>
                  </div>
                </div>
              </div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Định nghĩa (Tiếng Việt)</label>
                <textarea v-model="statusForm.definitionVi" rows="2" placeholder="Mô tả nhóm tuổi sản phẩm..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"></textarea>
              </div>
              <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Định nghĩa (English - tùy chọn)</label>
                <textarea v-model="statusForm.definitionEn" rows="2" placeholder="English definition..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"></textarea>
              </div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Hành động yêu cầu (mỗi dòng 1 hành động)</label>
                <textarea v-model="statusForm.actionsViText" rows="4" placeholder="Nhập mỗi hành động trên một dòng..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"></textarea>
              </div>
              <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Mẫu đề xuất gợi ý trong DOD Action (mỗi dòng 1 đề xuất)</label>
                <textarea v-model="statusForm.proposalOptionsText" rows="4" placeholder="Nhập mỗi mẫu đề xuất trên một dòng..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"></textarea>
              </div>
            </div>

            <div class="flex justify-end pt-2 border-t border-slate-100">
              <button type="submit" :disabled="savingStatus" class="px-6 py-2.5 bg-blue-600 hover:bg-blue-700 text-white font-bold rounded-xl text-sm shadow-sm transition-colors disabled:opacity-50">
                {{ savingStatus ? 'Đang lưu...' : (editingStatusId ? 'Lưu cập nhật' : 'Thêm quy định mới') }}
              </button>
            </div>
          </form>
        </div>

        <!-- Status Config Table -->
        <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
          <div class="p-5 border-b border-slate-100 bg-slate-50 flex flex-wrap justify-between items-center gap-2">
            <div>
              <h2 class="text-lg font-bold text-slate-800">Bảng Quy định Màu sắc &amp; Hành động theo Trạng thái D.O.D</h2>
              <p class="text-sm text-slate-500 mt-0.5">Nhấn vào từng dòng để sửa màu sắc, nội dung hoặc xóa. Thay đổi áp dụng ngay cho Báo cáo Hàng tồn kho &amp; DOD Action.</p>
            </div>
          </div>
          <div class="overflow-x-auto">
            <table class="w-full text-left border-collapse text-sm">
              <thead>
                <tr class="bg-[#FBE4D5] text-slate-900 border-b border-slate-300">
                  <th class="py-3 px-4 font-bold border-r border-slate-300 w-64">Mức DOD / Màu hiển thị</th>
                  <th class="py-3 px-4 font-bold border-r border-slate-300 w-72">Định nghĩa (Definition)</th>
                  <th class="py-3 px-4 font-bold border-r border-slate-300">Hành động yêu cầu (Action requested)</th>
                  <th class="py-3 px-3 font-bold text-center w-28">Thao tác</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-slate-200">
                <tr
                  v-for="def in dodDefinitions"
                  :key="def.id || def.level"
                  @click="editStatusConfig(def)"
                  :class="editingStatusId === def.id ? 'bg-blue-50/70' : 'hover:bg-blue-50/30'"
                  class="align-top cursor-pointer transition-colors"
                >
                  <td class="p-4 border-r border-slate-200">
                    <div
                      class="py-2.5 pr-3 rounded-lg font-bold shadow-sm border border-black/15"
                      :style="{ backgroundColor: def.bgColor, color: def.textColor, paddingLeft: '2ch' }"
                    >
                      {{ def.label }}
                    </div>
                    <div class="flex items-center justify-between text-[11px] text-slate-500 mt-2 font-mono">
                      <span>Mã: {{ def.level }}</span>
                      <span>{{ def.bgColor }}</span>
                    </div>
                  </td>
                  <td class="p-4 border-r border-slate-200 space-y-1.5">
                    <p class="text-slate-800 font-medium">{{ def.definitionVi }}</p>
                    <p v-if="def.definitionEn" class="text-xs text-slate-500 italic">{{ def.definitionEn }}</p>
                  </td>
                  <td class="p-4 border-r border-slate-200">
                    <ul class="space-y-1.5 list-disc list-inside text-slate-800">
                      <li v-for="(act, idx) in def.actionsVi" :key="idx" class="leading-relaxed">
                        <span>{{ act }}</span>
                      </li>
                    </ul>
                  </td>
                  <td class="p-4 text-center">
                    <div class="flex items-center justify-center gap-1.5">
                      <button @click.stop="editStatusConfig(def)" class="px-2.5 py-1.5 text-xs font-semibold text-blue-700 bg-blue-50 hover:bg-blue-100 rounded-lg transition-colors" title="Sửa">
                        Sửa
                      </button>
                      <button v-if="def.id" @click.stop="deleteStatusConfig(def)" class="p-1.5 text-red-500 hover:text-red-700 bg-red-50 hover:bg-red-100 rounded-lg transition-colors" title="Xóa">
                        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- TAB 1: DOD RULES TABLE & CRUD -->
      <template v-else>
        <!-- Add / Edit Form -->
        <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
          <div class="px-5 py-3.5 border-b border-slate-100 bg-slate-50 flex justify-between items-center">
            <h2 class="font-bold text-slate-800">
              {{ editingId ? 'Cập nhật nhóm DOD RULE' : 'Thêm nhóm DOD RULE mới' }}
            </h2>
            <button v-if="editingId" @click="resetForm" class="text-xs bg-slate-200 hover:bg-slate-300 text-slate-700 font-semibold px-3 py-1 rounded-lg">
              Hủy sửa
            </button>
          </div>

          <form @submit.prevent="saveRule" class="p-5 space-y-4">
            <div class="grid grid-cols-1 md:grid-cols-12 gap-4">
              <div class="md:col-span-6">
                <label class="block text-xs font-semibold text-slate-600 mb-1">DOD RULE (Tên nhóm sản phẩm) <span class="text-red-500">*</span></label>
                <input v-model="form.ruleName" required type="text" placeholder="VD: Regular Sparkling: Coke; Sprite; Fanta..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div class="md:col-span-2">
                <label class="block text-xs font-semibold text-slate-600 mb-1">Pack type</label>
                <input v-model="form.packType" list="packTypeList" type="text" placeholder="PET, RGB, CAN, BIB" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
                <datalist id="packTypeList">
                  <option value="PET" />
                  <option value="RGB" />
                  <option value="CAN" />
                  <option value="BIB" />
                </datalist>
              </div>
              <div class="md:col-span-4">
                <label class="block text-xs font-semibold text-slate-600 mb-1">Pack size</label>
                <input v-model="form.packSize" type="text" placeholder="VD: 300ml, 390ml, 600ml" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
            </div>

            <div class="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-6 gap-4">
              <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Shelf-life (A) <span class="text-red-500">*</span></label>
                <input v-model.number="form.shelfLifeDays" required type="number" min="1" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Durability (B) <span class="text-red-500">*</span></label>
                <input v-model.number="form.durabilityDays" required type="number" min="1" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div>
                <label class="block text-xs font-bold mb-1 flex items-center gap-1.5">
                  <span class="w-3 h-3 rounded-sm inline-block border border-black/20" style="background:#00B050"></span>
                  Normal (&le; ngày) *
                </label>
                <input v-model.number="form.normalDays" required type="number" min="0" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div>
                <label class="block text-xs font-bold mb-1 flex items-center gap-1.5">
                  <span class="w-3 h-3 rounded-sm inline-block border border-black/20" style="background:#92D050"></span>
                  Focus (&le; ngày) *
                </label>
                <input v-model.number="form.focusDays" required type="number" min="0" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div>
                <label class="block text-xs font-bold mb-1 flex items-center gap-1.5">
                  <span class="w-3 h-3 rounded-sm inline-block border border-black/20" style="background:#FFFF00"></span>
                  Clearance (&le; ngày) *
                </label>
                <input v-model.number="form.clearanceDays" required type="number" min="0" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <div>
                <label class="block text-xs font-bold mb-1 flex items-center gap-1.5">
                  <span class="w-3 h-3 rounded-sm inline-block border border-black/20" style="background:#FF0000"></span>
                  Disposal (&le; ngày) *
                </label>
                <input v-model.number="form.disposalDays" required type="number" min="1" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
            </div>

            <div class="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3 pt-2 border-t border-slate-100">
              <div class="flex-1 w-full sm:max-w-xl">
                <input v-model="form.note" type="text" placeholder="Ghi chú (tùy chọn)..." class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" />
              </div>
              <button type="submit" :disabled="saving" class="px-6 py-2.5 bg-blue-600 hover:bg-blue-700 text-white font-bold rounded-xl text-sm shadow-sm transition-colors disabled:opacity-50">
                {{ saving ? 'Đang lưu...' : (editingId ? 'Lưu cập nhật' : 'Thêm DOD Rule') }}
              </button>
            </div>
          </form>
        </div>

        <!-- Rules Table matching exact Excel DOD RULE layout -->
        <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden flex flex-col">
          <div class="p-4 border-b border-slate-100 bg-slate-50 flex flex-wrap justify-between items-center gap-3">
            <div class="flex items-center gap-3">
              <h2 class="font-bold text-slate-800">Bảng Quy chuẩn DOD RULE</h2>
              <span class="bg-blue-100 text-blue-700 text-xs font-bold px-2.5 py-1 rounded-full">
                {{ filteredRules.length }} dòng
              </span>
            </div>
            <div class="flex items-center gap-2 w-full sm:w-80">
              <input
                v-model="searchQuery"
                type="text"
                placeholder="Tìm theo nhóm SP, Pack type, Pack size..."
                class="w-full border border-slate-300 rounded-xl px-3.5 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none bg-white"
              />
            </div>
          </div>

          <div class="overflow-x-auto max-h-[650px] overflow-y-auto">
            <table class="w-full text-left border-collapse text-sm">
              <thead class="sticky top-0 z-10 text-xs border-b border-slate-400">
                <tr class="bg-[#8DB4E2] text-black">
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center w-12">STT</th>
                  <th class="py-2.5 px-4 font-bold border border-slate-400 min-w-[260px]">DOD RULE</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap">Pack type</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 whitespace-nowrap">Pack size</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap">
                    <div>Shelf-life</div>
                    <div class="italic font-normal">A</div>
                  </th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap">
                    <div>Durability</div>
                    <div class="italic font-normal">B</div>
                  </th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap text-white" style="background-color:#00B050">Normal</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap text-black" style="background-color:#92D050">Focus</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap text-black" style="background-color:#FFFF00">Clearance</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap text-white" style="background-color:#FF0000">Disposal</th>
                  <th class="py-2.5 px-3 font-bold border border-slate-400 text-center whitespace-nowrap sticky right-0 bg-[#8DB4E2]">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                <tr v-if="loading">
                  <td colspan="11" class="py-10 text-center text-slate-400 border border-slate-200">Đang tải dữ liệu...</td>
                </tr>
                <tr v-else-if="filteredRules.length === 0">
                  <td colspan="11" class="py-10 text-center text-slate-400 border border-slate-200">Chưa có quy chuẩn DOD nào. Nhấn "Nạp chuẩn mặc định (36 nhóm)" để khởi tạo.</td>
                </tr>
                <tr
                  v-else
                  v-for="(rule, index) in filteredRules"
                  :key="rule.id"
                  @click="editRule(rule)"
                  :class="editingId === rule.id ? 'bg-blue-50' : 'hover:bg-blue-50/40 bg-white'"
                  class="cursor-pointer transition-colors"
                >
                  <td class="py-2 px-3 border border-slate-300 text-center text-slate-500 font-medium">{{ index + 1 }}</td>
                  <td class="py-2 px-4 border border-slate-300 font-medium text-slate-900">{{ rule.ruleName }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-center font-semibold text-slate-700 whitespace-nowrap">{{ rule.packType || '' }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-slate-800 whitespace-nowrap">{{ rule.packSize || '' }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-right font-semibold text-slate-800 whitespace-nowrap">{{ rule.shelfLifeDays }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-right font-semibold text-slate-800 whitespace-nowrap">{{ rule.durabilityDays ?? rule.disposalDays }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-center font-bold whitespace-nowrap bg-emerald-50/70 text-emerald-900">&lt;={{ rule.normalDays }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-center font-bold whitespace-nowrap bg-lime-50/70 text-lime-950">&lt;={{ rule.focusDays }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-center font-bold whitespace-nowrap bg-yellow-50/70 text-amber-950">&lt;={{ rule.clearanceDays }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-center font-bold whitespace-nowrap bg-red-50/70 text-red-800">&lt;={{ rule.disposalDays }}</td>
                  <td class="py-2 px-3 border border-slate-300 text-center sticky right-0 bg-white">
                    <button @click.stop="deleteRule(rule.id)" class="text-red-500 hover:text-red-700 bg-red-50 hover:bg-red-100 p-1.5 rounded-lg transition-colors" title="Xóa">
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </template>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import * as XLSX from 'xlsx'

definePageMeta({
  layout: false,
  title: 'Quản lý DOD Rules'
})

const config = useRuntimeConfig()
const apiBase = config.public.apiBaseUrl

const activeTab = ref('RULES')
const rules = ref([])
const dodDefinitions = ref([])
const loading = ref(false)
const saving = ref(false)
const seeding = ref(false)
const searchQuery = ref('')
const editingId = ref(null)
const fileInput = ref(null)

// Status & Color Config CRUD state
const editingStatusId = ref(null)
const savingStatus = ref(false)
const seedingStatus = ref(false)
const bgColorPresets = [
  { name: 'Xanh lá (Normal)', color: '#00B050', text: '#FFFFFF' },
  { name: 'Xanh nhạt (Focus)', color: '#92D050', text: '#000000' },
  { name: 'Vàng (Clearance)', color: '#FFFF00', text: '#000000' },
  { name: 'Cam (Cảnh báo)', color: '#F97316', text: '#FFFFFF' },
  { name: 'Đỏ (Disposal)', color: '#FF0000', text: '#FFFFFF' },
  { name: 'Đỏ đậm (Write Off)', color: '#7F1D1D', text: '#FFFFFF' },
  { name: 'Xanh dương', color: '#2563EB', text: '#FFFFFF' },
  { name: 'Tím', color: '#7C3AED', text: '#FFFFFF' }
]
const statusForm = ref({
  levelCode: '',
  displayOrder: 1,
  label: '',
  shortLabel: '',
  bgColor: '#00B050',
  textColor: '#FFFFFF',
  definitionVi: '',
  definitionEn: '',
  actionsViText: '',
  proposalOptionsText: '',
  defaultLabelText: ''
})

const applyBgPreset = (preset) => {
  statusForm.value.bgColor = preset.color
  statusForm.value.textColor = preset.text
}

const resetStatusForm = () => {
  editingStatusId.value = null
  statusForm.value = {
    levelCode: '',
    displayOrder: (dodDefinitions.value.length || 0) + 1,
    label: '',
    shortLabel: '',
    bgColor: '#00B050',
    textColor: '#FFFFFF',
    definitionVi: '',
    definitionEn: '',
    actionsViText: '',
    proposalOptionsText: '',
    defaultLabelText: ''
  }
}

const editStatusConfig = (def) => {
  editingStatusId.value = def.id || null
  statusForm.value = {
    levelCode: def.level || '',
    displayOrder: def.displayOrder || 1,
    label: def.label || '',
    shortLabel: def.shortLabel || '',
    bgColor: def.bgColor || '#00B050',
    textColor: def.textColor || '#FFFFFF',
    definitionVi: def.definitionVi || '',
    definitionEn: def.definitionEn || '',
    actionsViText: (def.actionsVi || []).join('\n'),
    proposalOptionsText: (def.proposalOptions || []).join('\n'),
    defaultLabelText: def.defaultLabelText || ''
  }
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

const saveStatusConfig = async () => {
  savingStatus.value = true
  try {
    const payload = {
      levelCode: statusForm.value.levelCode?.trim() || '',
      displayOrder: Number(statusForm.value.displayOrder) || (dodDefinitions.value.length + 1),
      label: statusForm.value.label.trim(),
      shortLabel: statusForm.value.shortLabel?.trim() || statusForm.value.label.trim(),
      bgColor: statusForm.value.bgColor || '#00B050',
      textColor: statusForm.value.textColor || '#FFFFFF',
      definitionVi: statusForm.value.definitionVi?.trim() || '',
      definitionEn: statusForm.value.definitionEn?.trim() || '',
      actionsVi: statusForm.value.actionsViText.split('\n').map(s => s.trim()).filter(Boolean),
      proposalOptions: statusForm.value.proposalOptionsText.split('\n').map(s => s.trim()).filter(Boolean),
      defaultLabelText: statusForm.value.defaultLabelText?.trim() || statusForm.value.label.trim()
    }

    const url = editingStatusId.value
      ? `${apiBase}/DodRules/StatusConfigs/${editingStatusId.value}`
      : `${apiBase}/DodRules/StatusConfigs`
    const method = editingStatusId.value ? 'PUT' : 'POST'
    const res = await fetch(url, {
      method,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    })

    if (!res.ok) {
      const msg = await res.text()
      alert(msg || 'Lỗi khi lưu quy định màu sắc & hành động!')
      return
    }

    await fetchMetadata()
    resetStatusForm()
  } catch (err) {
    console.error('Lỗi lưu cấu hình màu DOD:', err)
    alert('Không thể kết nối máy chủ!')
  } finally {
    savingStatus.value = false
  }
}

const deleteStatusConfig = async (def) => {
  if (!def.id) return
  if (!confirm(`Bạn có chắc muốn xóa quy định "${def.label}"?`)) return
  try {
    const res = await fetch(`${apiBase}/DodRules/StatusConfigs/${def.id}`, { method: 'DELETE' })
    if (res.ok) {
      await fetchMetadata()
      if (editingStatusId.value === def.id) resetStatusForm()
    }
  } catch (err) {
    console.error('Lỗi xóa cấu hình màu DOD:', err)
  }
}

const seedDefaultStatusConfigs = async () => {
  if (!confirm('Khôi phục 5 mức màu sắc & hành động DOD chuẩn mặc định (Normal, Focus, Clearance, Disposal, Write Off)?')) return
  seedingStatus.value = true
  try {
    const res = await fetch(`${apiBase}/DodRules/StatusConfigs/SeedDefaults`, { method: 'POST' })
    if (res.ok) {
      const data = await res.json()
      alert(data.message || 'Đã khôi phục mặc định!')
      await fetchMetadata()
      resetStatusForm()
    }
  } catch (err) {
    console.error('Lỗi khôi phục màu DOD:', err)
  } finally {
    seedingStatus.value = false
  }
}

const form = ref({
  ruleName: '',
  packType: '',
  packSize: '',
  shelfLifeDays: 180,
  durabilityDays: 180,
  normalDays: 30,
  focusDays: 70,
  clearanceDays: 135,
  disposalDays: 180,
  note: '',
  isActive: true
})

const filteredRules = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  return rules.value.filter(r => {
    if (!q) return true
    return (
      (r.ruleName && r.ruleName.toLowerCase().includes(q)) ||
      (r.packType && r.packType.toLowerCase().includes(q)) ||
      (r.packSize && r.packSize.toLowerCase().includes(q))
    )
  })
})

const resetForm = () => {
  editingId.value = null
  form.value = {
    ruleName: '',
    packType: '',
    packSize: '',
    shelfLifeDays: 180,
    durabilityDays: 180,
    normalDays: 30,
    focusDays: 70,
    clearanceDays: 135,
    disposalDays: 180,
    note: '',
    isActive: true
  }
}

const fetchRules = async () => {
  loading.value = true
  try {
    const res = await fetch(`${apiBase}/DodRules`)
    if (res.ok) {
      rules.value = await res.json()
    }
  } catch (err) {
    console.error('Lỗi tải DOD Rules:', err)
  } finally {
    loading.value = false
  }
}

const fetchMetadata = async () => {
  try {
    const res = await fetch(`${apiBase}/DodRules/Metadata`)
    if (res.ok) {
      dodDefinitions.value = await res.json()
    }
  } catch (err) {
    console.error('Lỗi tải DOD Metadata:', err)
  }
}

const editRule = (rule) => {
  editingId.value = rule.id
  form.value = {
    ruleName: rule.ruleName || '',
    packType: rule.packType || '',
    packSize: rule.packSize || '',
    shelfLifeDays: rule.shelfLifeDays,
    durabilityDays: rule.durabilityDays ?? rule.disposalDays,
    normalDays: rule.normalDays,
    focusDays: rule.focusDays,
    clearanceDays: rule.clearanceDays,
    disposalDays: rule.disposalDays,
    note: rule.note || '',
    isActive: rule.isActive
  }
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

const saveRule = async () => {
  saving.value = true
  try {
    const payload = {
      ruleScope: 'GROUP',
      maSanPham: null,
      ruleName: form.value.ruleName.trim(),
      packType: form.value.packType?.trim() || null,
      packSize: form.value.packSize?.trim() || null,
      shelfLifeDays: Number(form.value.shelfLifeDays),
      durabilityDays: Number(form.value.durabilityDays || form.value.disposalDays),
      normalDays: Number(form.value.normalDays),
      focusDays: Number(form.value.focusDays),
      newFocusDays: null,
      clearanceDays: Number(form.value.clearanceDays),
      disposalDays: Number(form.value.disposalDays),
      note: form.value.note?.trim() || null,
      isActive: true
    }

    const url = editingId.value ? `${apiBase}/DodRules/${editingId.value}` : `${apiBase}/DodRules`
    const method = editingId.value ? 'PUT' : 'POST'
    const res = await fetch(url, {
      method,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    })

    if (!res.ok) {
      const msg = await res.text()
      alert(msg || 'Lỗi khi lưu DOD Rule!')
      return
    }

    await fetchRules()
    resetForm()
  } catch (err) {
    console.error('Lỗi lưu DOD Rule:', err)
    alert('Không thể kết nối đến máy chủ!')
  } finally {
    saving.value = false
  }
}

const deleteRule = async (id) => {
  if (!confirm('Bạn có chắc chắn muốn xóa quy chuẩn DOD này?')) return
  try {
    const res = await fetch(`${apiBase}/DodRules/${id}`, { method: 'DELETE' })
    if (res.ok) {
      await fetchRules()
      if (editingId.value === id) resetForm()
    }
  } catch (err) {
    console.error('Lỗi xóa DOD Rule:', err)
  }
}

const seedDefaults = async () => {
  if (!confirm('Nạp/cập nhật toàn bộ 36 nhóm DOD Rules mặc định theo bảng chuẩn?')) return
  seeding.value = true
  try {
    const res = await fetch(`${apiBase}/DodRules/SeedDefaults?force=true`, { method: 'POST' })
    if (res.ok) {
      const data = await res.json()
      alert(data.message || `Đã nạp ${data.seededCount} quy chuẩn DOD.`)
      await fetchRules()
    } else {
      alert('Không thể nạp quy chuẩn mặc định!')
    }
  } catch (err) {
    console.error('Lỗi nạp mặc định:', err)
    alert('Lỗi kết nối khi nạp mặc định!')
  } finally {
    seeding.value = false
  }
}

const exportExcel = () => {
  const rows = filteredRules.value.map(r => ({
    'DOD RULE': r.ruleName,
    'Pack type': r.packType || '',
    'Pack size': r.packSize || '',
    'Shelf-life': r.shelfLifeDays,
    'Durability': r.durabilityDays ?? r.disposalDays,
    'Normal': `<=${r.normalDays}`,
    'Focus': `<=${r.focusDays}`,
    'Clearance': `<=${r.clearanceDays}`,
    'Disposal': `<=${r.disposalDays}`
  }))

  const ws = XLSX.utils.json_to_sheet(rows)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'DOD rule')
  XLSX.writeFile(wb, `DOD_Rules_${new Date().toISOString().slice(0, 10)}.xlsx`)
}

const triggerUpload = () => {
  fileInput.value?.click()
}

const parseDaysNumber = (val) => {
  if (val === null || val === undefined || val === '') return null
  if (typeof val === 'number') return Math.round(val)
  const m = String(val).match(/\d+/)
  return m ? parseInt(m[0], 10) : null
}

const handleFileUpload = async (e) => {
  const file = e.target.files?.[0]
  if (!file) return
  try {
    const data = await file.arrayBuffer()
    const wb = XLSX.read(data, { type: 'array' })
    const sheetName = wb.SheetNames.find(s => s.toLowerCase().includes('dod rule')) || wb.SheetNames[0]
    const ws = wb.Sheets[sheetName]
    const jsonRows = XLSX.utils.sheet_to_json(ws, { defval: '' })

    const items = []
    let lastGroupName = ''
    for (const row of jsonRows) {
      const normalized = {}
      for (const k of Object.keys(row)) {
        normalized[k.trim().toLowerCase()] = row[k]
      }
      const grp = String(normalized['dod rule'] || normalized['nhóm sản phẩm'] || '').trim()
      if (grp) lastGroupName = grp.replace(/\s+/g, ' ')
      const normal = parseDaysNumber(normalized['normal'])
      const newFocus = parseDaysNumber(normalized['new focus'])
      const focus = newFocus ?? parseDaysNumber(normalized['focus'])
      const clearance = parseDaysNumber(normalized['clearance'])
      const disposal = parseDaysNumber(normalized['disposal'])
      const shelfLife = parseDaysNumber(normalized['shelf-life'] ?? normalized['shelf life']) ?? disposal
      const durability = parseDaysNumber(normalized['durability']) ?? disposal

      if (!lastGroupName || normal === null || disposal === null) continue
      items.push({
        ruleScope: 'GROUP',
        maSanPham: null,
        ruleName: lastGroupName,
        packType: String(normalized['pack type'] || '').trim() || null,
        packSize: String(normalized['pack size'] || '').trim() || null,
        shelfLifeDays: shelfLife || disposal,
        durabilityDays: durability || disposal,
        normalDays: normal,
        focusDays: focus ?? normal,
        newFocusDays: null,
        clearanceDays: clearance ?? disposal,
        disposalDays: disposal,
        note: String(normalized['note'] || normalized['ghi chú'] || '').trim() || null,
        isActive: true
      })
    }

    if (items.length === 0) {
      alert('Không tìm thấy dòng dữ liệu DOD Rule hợp lệ trong file Excel!')
      return
    }

    const res = await fetch(`${apiBase}/DodRules/BulkUpsert`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(items)
    })

    if (res.ok) {
      const result = await res.json()
      alert(`Upload thành công! Thêm mới: ${result.inserted}, Cập nhật: ${result.updated}`)
      await fetchRules()
    } else {
      alert('Lỗi khi upload DOD Rules lên máy chủ!')
    }
  } catch (err) {
    console.error('Lỗi đọc file Excel:', err)
    alert('Không thể đọc file Excel!')
  } finally {
    if (fileInput.value) fileInput.value.value = ''
  }
}

onMounted(async () => {
  await Promise.all([fetchRules(), fetchMetadata()])
  resetStatusForm()
})
</script>
