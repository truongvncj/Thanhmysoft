<template>
  <div class="h-screen bg-slate-50 flex flex-col font-sans overflow-hidden">
    
    <div class="bg-indigo-600 text-white px-6 py-4 flex items-center gap-4 shadow-md z-10 shrink-0">
      <NuxtLink to="/admin" class="hover:bg-white/20 p-2 rounded-full transition-colors">
        <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
      </NuxtLink>
      <div>
        <h1 class="text-xl font-bold tracking-wide">Quản lý Sản Phẩm</h1>
        <p class="text-indigo-200 text-sm">Danh mục sản phẩm theo từng kho hàng</p>
      </div>
    </div>

    <div class="flex-1 overflow-y-auto p-4 md:p-6 flex flex-col gap-6 relative">
      
      <!-- Top Action Bar -->
      <div class="bg-white p-4 rounded-2xl shadow-sm border border-slate-200 flex flex-col sm:flex-row gap-4 justify-between items-center z-20">
        <div class="flex flex-col sm:flex-row items-center gap-4 sm:gap-6 w-full">
          <!-- Chọn Kho -->
          <div class="flex items-center gap-3 flex-1 sm:flex-none">
            <label class="font-semibold text-slate-700 whitespace-nowrap">Chọn Kho:</label>
            <select 
              v-model="selectedKhohangId" 
              @change="fetchSanphamData"
              class="w-full sm:w-64 border border-slate-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-blue-500 focus:border-blue-500 transition-all outline-none bg-slate-50"
            >
              <option value="" disabled>-- Chọn kho hàng --</option>
              <option v-for="kho in khohangs" :key="kho.id" :value="kho.id">
                {{ kho.tenKho }}
              </option>
            </select>
          </div>


        </div>
      </div>

            <div v-if="selectedKhohangId" class="flex items-center gap-4 border-b border-slate-200 mt-2 px-2">
        <button 
          @click="activeTab = 'Thành phẩm'; resetForm()" 
          :class="['px-4 py-2 font-medium transition-colors border-b-2', activeTab === 'Thành phẩm' ? 'border-blue-600 text-blue-600' : 'border-transparent text-slate-500 hover:text-slate-700']"
        >
          Thành phẩm
        </button>
        <button 
          @click="activeTab = 'Vỏ'; resetForm()" 
          :class="['px-4 py-2 font-medium transition-colors border-b-2', activeTab === 'Vỏ' ? 'border-blue-600 text-blue-600' : 'border-transparent text-slate-500 hover:text-slate-700']"
        >
          Vỏ
        </button>
        <button 
          @click="activeTab = 'Pallet'; resetForm()" 
          :class="['px-4 py-2 font-medium transition-colors border-b-2', activeTab === 'Pallet' ? 'border-blue-600 text-blue-600' : 'border-transparent text-slate-500 hover:text-slate-700']"
        >
          Pallet
        </button>
      </div>

      <div v-if="selectedKhohangId" class="flex flex-col gap-6">
        
        <!-- Top Row: Form -->
        <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden flex flex-col relative">
          <div v-if="saving" class="absolute inset-0 bg-white/50 backdrop-blur-sm z-10 flex items-center justify-center">
            <div class="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
          </div>
          <div class="bg-slate-50 border-b border-slate-100 px-5 py-3 flex justify-between items-center flex-wrap gap-2">
            <div class="flex items-center gap-3">
              <h3 class="font-bold text-slate-700">{{ isEditing ? tabMeta.editTitle : tabMeta.addTitle }}</h3>
              <button v-if="isEditing" @click="resetForm" class="text-xs bg-slate-200 text-slate-700 px-2 py-1 rounded hover:bg-slate-300">Hủy sửa</button>
            </div>
            <div class="flex items-center gap-2">
              <button @click="exportExcel" class="flex items-center justify-center gap-1.5 bg-emerald-50 text-emerald-700 hover:bg-emerald-100 border border-emerald-200 px-3 py-1.5 rounded-full text-sm font-medium transition-colors">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
                Kết xuất Excel
              </button>
              <button @click="triggerUpload" class="flex items-center justify-center gap-1.5 bg-blue-50 text-blue-700 hover:bg-blue-100 border border-blue-200 px-3 py-1.5 rounded-full text-sm font-medium transition-colors relative overflow-hidden">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12"></path></svg>
                Upload Excel
              </button>
              <input type="file" ref="fileInput" @change="handleFileUpload" accept=".xlsx, .xls" class="hidden" />
            </div>
          </div>
          
          <div class="p-5 overflow-y-auto custom-scrollbar flex-1">
            <form @submit.prevent="saveItem" class="space-y-4">
              
              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div>
                  <label class="block text-xs font-semibold text-slate-600 mb-1">{{ tabMeta.codeLabel }} <span class="text-red-500">*</span></label>
                  <input v-model="form.maSanPham" required type="text" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" :placeholder="tabMeta.codePlaceholder" />
                </div>
                <div class="md:col-span-2">
                  <label class="block text-xs font-semibold text-slate-600 mb-1">{{ tabMeta.nameLabel }} <span class="text-red-500">*</span></label>
                  <input v-model="form.tenSanPham" required type="text" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" :placeholder="tabMeta.namePlaceholder" />
                </div>
              </div>

              <!-- Thành phẩm: đầy đủ tiêu chí Master Data -->
              <template v-if="activeTab === 'Thành phẩm'">
                <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
                  <div>
                    <label class="block text-xs font-semibold text-slate-600 mb-1">Type (Loại bao bì)</label>
                    <input
                      v-model="form.packType"
                      list="packTypeOptions"
                      type="text"
                      class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
                      placeholder="VD: PET, CAN Sleek, BIB, RGB..."
                    />
                    <datalist id="packTypeOptions">
                      <option value="PET" />
                      <option value="CAN Sleek" />
                      <option value="CAN" />
                      <option value="RGB" />
                      <option value="BIB" />
                      <option value="CO2" />
                    </datalist>
                  </div>
                  <div>
                    <label class="block text-xs font-semibold text-slate-600 mb-1">Size (Dung tích)</label>
                    <input
                      v-model="form.packSize"
                      list="packSizeOptions"
                      type="text"
                      class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
                      placeholder="VD: 320ml, 390ml, 1.5L..."
                    />
                    <datalist id="packSizeOptions">
                      <option value="170ml" />
                      <option value="180ml" />
                      <option value="200ml" />
                      <option value="235ml" />
                      <option value="250ml" />
                      <option value="297ml" />
                      <option value="300ml" />
                      <option value="320ml" />
                      <option value="327ml" />
                      <option value="330ml" />
                      <option value="350ml" />
                      <option value="355ml" />
                      <option value="390ml" />
                      <option value="450ml" />
                      <option value="510ml" />
                      <option value="600ml" />
                      <option value="1L" />
                      <option value="1.5L" />
                      <option value="1.85L" />
                      <option value="2.25L" />
                      <option value="10L" />
                      <option value="20L" />
                    </datalist>
                  </div>
                  <div>
                    <label class="block text-xs font-semibold text-slate-600 mb-1">Định Lượng (PC/PL)</label>
                    <input v-model.number="form.dinhLuong" type="number" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" placeholder="VD: 105, 110, 130..." />
                  </div>
                  <div>
                    <label class="block text-xs font-semibold text-slate-600 mb-1">Đơn Vị Tính</label>
                    <input
                      v-model="form.donViTinh"
                      list="donViTinhOptions"
                      type="text"
                      class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
                      :placeholder="tabMeta.unitPlaceholder"
                    />
                  </div>
                </div>

                <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div>
                    <label class="block text-xs font-semibold text-slate-600 mb-1">Shelf Life (Ngày)</label>
                    <input v-model.number="form.shelfLife" type="number" min="0" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" placeholder="VD: 180, 365..." />
                  </div>
                  <div>
                    <label class="block text-xs font-semibold text-slate-600 mb-1">Block Stacking (Số tầng xếp tối đa)</label>
                    <input v-model.number="form.blockStacking" type="number" step="0.5" min="1" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" placeholder="Chỉ nhập số (VD: 1, 2, 2.5, 3)" />
                    <p class="text-[11px] text-slate-400 mt-1">Số tầng xếp chồng tối đa trong 1 dãy (2 đầu dãy luôn xếp 1 tầng an toàn).</p>
                  </div>
                </div>

                <div class="grid grid-cols-1 md:grid-cols-12 gap-4 items-end">
                  <div class="md:col-span-6">
                    <div class="flex items-center justify-between mb-1">
                      <label class="block text-xs font-semibold text-slate-600">Nhóm DOD Rule</label>
                      <NuxtLink to="/admin/dod-rules" class="text-xs text-blue-600 hover:underline font-medium">Xem bảng DOD Rules</NuxtLink>
                    </div>
                    <select
                      v-model="form.dodRuleId"
                      @change="onSelectDodRule"
                      class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none bg-white"
                    >
                      <option :value="null">-- Chọn nhóm DOD Rule --</option>
                      <option v-for="rule in dodRules" :key="rule.id" :value="rule.id">
                        {{ formatDodRuleOption(rule) }}
                      </option>
                    </select>
                  </div>

                  <div class="md:col-span-6 flex flex-wrap items-center gap-4 pb-1.5">
                    <label class="inline-flex items-center gap-2 px-3 py-2 rounded-lg border cursor-pointer transition-colors" :class="form.isCanTet ? 'bg-red-50 border-red-300 text-red-800 font-semibold' : 'bg-slate-50 border-slate-200 text-slate-700 hover:bg-slate-100'">
                      <input v-model="form.isCanTet" type="checkbox" class="w-4 h-4 text-red-600 rounded cursor-pointer" />
                      <span class="text-xs font-semibold">CAN TẾT (Sản phẩm mùa vụ)</span>
                    </label>
                    <label class="inline-flex items-center gap-2 px-3 py-2 rounded-lg border cursor-pointer transition-colors" :class="form.isPetCore ? 'bg-blue-50 border-blue-300 text-blue-800 font-semibold' : 'bg-slate-50 border-slate-200 text-slate-700 hover:bg-slate-100'">
                      <input v-model="form.isPetCore" type="checkbox" class="w-4 h-4 text-blue-600 rounded cursor-pointer" />
                      <span class="text-xs font-semibold">PET 390/600/1.5L/2.25L (Coke, Sprite, Fanta)</span>
                    </label>
                  </div>
                </div>
              </template>

              <!-- Vỏ & Pallet -->
              <div v-else class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label class="block text-xs font-semibold text-slate-600 mb-1">Định Lượng (CS/PL)</label>
                  <input v-model.number="form.dinhLuong" type="number" class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none" placeholder="Nhập số lượng..." />
                </div>
                <div>
                  <label class="block text-xs font-semibold text-slate-600 mb-1">Đơn Vị Tính</label>
                  <input
                    v-model="form.donViTinh"
                    list="donViTinhOptions"
                    type="text"
                    class="w-full border border-slate-300 rounded-lg px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
                    :placeholder="tabMeta.unitPlaceholder"
                  />
                </div>
              </div>

              <datalist id="donViTinhOptions">
                <template v-if="activeTab === 'Vỏ'">
                  <option value="Cái" />
                  <option value="Két" />
                  <option value="Pallet" />
                  <option value="Bình" />
                  <option value="Chai" />
                </template>
                <template v-else-if="activeTab === 'Pallet'">
                  <option value="Cái" />
                  <option value="Pallet" />
                  <option value="Bộ" />
                  <option value="Chiếc" />
                </template>
                <template v-else>
                  <option value="Thùng" />
                  <option value="Két" />
                  <option value="Bình" />
                  <option value="Lốc" />
                  <option value="Chai" />
                  <option value="Lon" />
                  <option value="Pallet" />
                </template>
              </datalist>

              <div class="pt-4 mt-2 border-t border-slate-100 flex justify-end">
                <button type="submit" class="w-full md:w-auto bg-blue-600 text-white font-bold py-2 px-8 rounded-xl hover:bg-blue-700 transition-colors shadow-md flex items-center justify-center gap-2">
                  <svg v-if="saving" class="animate-spin h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24"><circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle><path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path></svg>
                  <span v-else>{{ isEditing ? 'Lưu Cập Nhật' : tabMeta.submitAddText }}</span>
                </button>
              </div>
            </form>
          </div>
        </div>

        <!-- Bottom Row: Table Data -->
        <div class="flex-1 bg-white rounded-2xl shadow-sm border border-slate-200 p-0 overflow-hidden flex flex-col">
          <div class="bg-slate-50 border-b border-slate-100 px-5 py-3 flex flex-wrap justify-between items-center gap-3">
            <div class="flex items-center gap-3">
              <h3 class="font-bold text-slate-700">{{ tabMeta.listTitle }}</h3>
              <span class="text-xs bg-blue-100 text-blue-700 font-bold px-2 py-1 rounded-md">Tổng số: {{ filteredDisplaySanPhams.length }}</span>
            </div>
            <input
              v-model="searchQuery"
              type="text"
              placeholder="Tìm mã SP, tên SP, Type, Size..."
              class="w-full sm:w-72 border border-slate-300 rounded-lg px-3 py-1.5 text-sm bg-white focus:ring-2 focus:ring-blue-500 outline-none"
            />
          </div>
          
          <div class="flex-1 overflow-auto custom-scrollbar relative">
            <div v-if="loadingData" class="absolute inset-0 bg-white/50 backdrop-blur-sm z-10 flex flex-col items-center justify-center">
              <div class="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mb-2"></div>
              <p class="text-sm text-slate-500 font-medium">Đang tải dữ liệu...</p>
            </div>

            <table class="w-full text-sm text-left whitespace-nowrap min-w-[600px]">
              <thead class="text-xs text-slate-500 uppercase bg-slate-50 sticky top-0 z-10 shadow-sm">
                <tr>
                  <th class="py-3 px-4 border-r border-slate-100 font-bold">{{ tabMeta.codeLabel }}</th>
                  <th class="py-3 px-4 border-r border-slate-100 font-bold">{{ tabMeta.nameLabel }}</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-center" v-if="activeTab === 'Thành phẩm'">Type</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-center" v-if="activeTab === 'Thành phẩm'">Size</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-right">{{ activeTab === 'Thành phẩm' ? 'PC/PL' : 'Định Lượng (CS/PL)' }}</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold">ĐVT</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-right" v-if="activeTab === 'Thành phẩm'">Shelf Life (Ngày)</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-center" v-if="activeTab === 'Thành phẩm'" title="Số tầng xếp tối đa trong 1 dãy">Block Stacking</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-center" v-if="activeTab === 'Thành phẩm'">CAN TẾT</th>
                  <th class="py-3 px-3 border-r border-slate-100 font-bold text-center" v-if="activeTab === 'Thành phẩm'">PET Chính</th>
                  <th class="py-3 px-4 border-r border-slate-100 font-bold" v-if="activeTab === 'Thành phẩm'">Nhóm DOD Rule</th>
                  <th class="py-3 px-4 border-l border-slate-100 bg-slate-50 sticky right-0 shadow-[-4px_0_6px_-1px_rgba(0,0,0,0.05)] w-20 text-center font-bold">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                <tr v-if="filteredDisplaySanPhams.length === 0 && !loadingData">
                  <td :colspan="activeTab === 'Thành phẩm' ? 12 : 5" class="py-8 text-center text-slate-400">
                    {{ tabMeta.emptyText }}
                  </td>
                </tr>
                <tr 
                  v-for="(item, index) in filteredDisplaySanPhams" 
                  :key="item.id" 
                  class="border-b border-slate-100 hover:bg-blue-50/50 transition-colors cursor-pointer"
                  :class="{'bg-blue-50/30': editingId === item.id}"
                  @click="editItem(item)"
                >
                  <td class="py-2 px-4 border-r border-slate-100 font-semibold text-blue-700">{{ item.maSanPham }}</td>
                  <td class="py-2 px-4 border-r border-slate-100 truncate max-w-[280px]" :title="item.tenSanPham">{{ item.tenSanPham }}</td>
                  <td class="py-2 px-3 border-r border-slate-100 text-center" v-if="activeTab === 'Thành phẩm'">{{ item.packType || '' }}</td>
                  <td class="py-2 px-3 border-r border-slate-100 text-center" v-if="activeTab === 'Thành phẩm'">{{ item.packSize || '' }}</td>
                  <td class="py-2 px-3 border-r border-slate-100 text-right">{{ item.dinhLuong }}</td>
                  <td class="py-2 px-3 border-r border-slate-100">{{ item.donViTinh }}</td>
                  <td class="py-2 px-3 border-r border-slate-100 text-right" v-if="activeTab === 'Thành phẩm'">{{ item.shelfLife }}</td>
                  <td class="py-2 px-3 border-r border-slate-100 text-center font-bold text-slate-800" v-if="activeTab === 'Thành phẩm'">
                    <span v-if="item.blockStacking !== null && item.blockStacking !== undefined" class="px-2 py-0.5 rounded bg-slate-100 text-slate-800 border border-slate-200">{{ item.blockStacking }}</span>
                  </td>
                  <td class="py-2 px-3 border-r border-slate-100 text-center" v-if="activeTab === 'Thành phẩm'">
                    <span v-if="item.isCanTet" class="px-2 py-0.5 rounded-full text-xs font-bold bg-red-100 text-red-700 border border-red-200">✓ Can Tết</span>
                  </td>
                  <td class="py-2 px-3 border-r border-slate-100 text-center" v-if="activeTab === 'Thành phẩm'">
                    <span v-if="item.isPetCore" class="px-2 py-0.5 rounded-full text-xs font-bold bg-blue-100 text-blue-700">✓</span>
                  </td>
                  <td class="py-2 px-4 border-r border-slate-100 max-w-[260px] truncate" v-if="activeTab === 'Thành phẩm'" :title="getDodRuleDisplay(item)">
                    <span v-if="item.dodRuleId" class="inline-flex items-center px-2 py-0.5 rounded-md text-xs font-semibold bg-emerald-50 text-emerald-800 border border-emerald-200">
                      {{ getDodRuleDisplay(item) }}
                    </span>
                    <span v-else class="text-xs text-slate-400 italic">Chưa gán</span>
                  </td>
                  <td class="py-2 px-4 border-l border-slate-100 bg-white sticky right-0 shadow-[-4px_0_6px_-1px_rgba(0,0,0,0.05)] text-center">
                    <button @click.stop="deleteItem(item.id)" class="text-red-500 hover:text-red-700 bg-red-50 hover:bg-red-100 p-1.5 rounded-lg transition-colors" title="Xóa">
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"></path></svg>
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

      </div>

      <!-- Placeholder when no warehouse selected -->
      <div v-else class="flex-1 flex flex-col items-center justify-center bg-white rounded-2xl shadow-sm border border-slate-200 text-slate-400 p-12">
        <svg class="w-20 h-20 mb-4 text-slate-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4"></path></svg>
        <p class="text-lg font-medium">Vui lòng chọn một kho hàng phía trên để quản lý Sản phẩm.</p>
      </div>

    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import * as XLSX from 'xlsx'

definePageMeta({
  layout: false
})

const config = useRuntimeConfig();
const apiBase = config.public.apiBaseUrl

const khohangs = ref([])
const selectedKhohangId = ref('')
const sanPhams = ref([])
const dodRules = ref([])

const loadingData = ref(false)
const saving = ref(false)


const activeTab = ref('Thành phẩm')
const searchQuery = ref('')

const tabMeta = computed(() => {
  if (activeTab.value === 'Vỏ') {
    return {
      addTitle: 'Thêm vỏ mới',
      editTitle: 'Cập nhật vỏ',
      submitAddText: 'Thêm Vỏ',
      listTitle: 'Danh sách Vỏ',
      codeLabel: 'Mã Vỏ',
      nameLabel: 'Tên Vỏ',
      codePlaceholder: 'Nhập mã vỏ...',
      namePlaceholder: 'Nhập tên vỏ...',
      unitPlaceholder: 'VD: Cái, Két, Pallet...',
      emptyText: 'Chưa có vỏ nào.',
      deleteConfirm: 'Bạn có chắc muốn xóa vỏ này?',
      filePrefix: 'DanhSachVo',
      sheetName: 'DanhSachVo'
    }
  }
  if (activeTab.value === 'Pallet') {
    return {
      addTitle: 'Thêm pallet mới',
      editTitle: 'Cập nhật pallet',
      submitAddText: 'Thêm Pallet',
      listTitle: 'Danh sách Pallet',
      codeLabel: 'Mã Pallet',
      nameLabel: 'Tên Pallet',
      codePlaceholder: 'Nhập mã pallet...',
      namePlaceholder: 'Nhập tên pallet...',
      unitPlaceholder: 'VD: Cái, Pallet...',
      emptyText: 'Chưa có pallet nào.',
      deleteConfirm: 'Bạn có chắc muốn xóa pallet này?',
      filePrefix: 'DanhSachPallet',
      sheetName: 'DanhSachPallet'
    }
  }
  return {
    addTitle: 'Thêm Sản Phẩm Mới',
    editTitle: 'Cập nhật Sản Phẩm',
    submitAddText: 'Thêm Sản Phẩm',
    listTitle: 'Danh sách Sản Phẩm',
    codeLabel: 'Mã Sản Phẩm',
    nameLabel: 'Tên Sản Phẩm',
    codePlaceholder: 'Nhập mã SP...',
    namePlaceholder: 'Nhập tên SP...',
    unitPlaceholder: 'VD: Thùng, Két, Bình...',
    emptyText: 'Chưa có sản phẩm nào.',
    deleteConfirm: 'Bạn có chắc muốn xóa sản phẩm này?',
    filePrefix: 'DanhSachSanPham',
    sheetName: 'DanhSachSanPham'
  }
})

const filteredDisplaySanPhams = computed(() => {
  const q = searchQuery.value.trim().toLowerCase()
  return sanPhams.value.filter(s => {
    if (s.loaiSanPham !== activeTab.value) return false
    if (!q) return true
    return (
      (s.maSanPham && s.maSanPham.toLowerCase().includes(q)) ||
      (s.tenSanPham && s.tenSanPham.toLowerCase().includes(q)) ||
      (s.packType && s.packType.toLowerCase().includes(q)) ||
      (s.packSize && s.packSize.toLowerCase().includes(q))
    )
  })
})

const isEditing = ref(false)
const editingId = ref(null)

const defaultForm = {
  maSanPham: '',
  tenSanPham: '',
  packType: '',
  packSize: '',
  dinhLuong: null,
  donViTinh: '',
  shelfLife: null,
  blockStacking: null,
  isCanTet: false,
  isPetCore: false,
  dodRuleId: null,
  loaiSanPham: 'Thành phẩm'
}

const form = ref({ ...defaultForm })
const fileInput = ref(null)

const formatDodRuleOption = (rule) => {
  if (!rule) return ''
  const parts = [rule.ruleName]
  if (rule.packType) parts.push(rule.packType)
  if (rule.packSize) parts.push(rule.packSize)
  return `${parts.join(' | ')} (N<=${rule.normalDays}, F<=${rule.focusDays}, C<=${rule.clearanceDays}, D<=${rule.disposalDays})`
}

const getDodRuleDisplay = (item) => {
  const rule = item.dodRule || dodRules.value.find(r => r.id === item.dodRuleId)
  if (!rule) return ''
  return [rule.ruleName, rule.packType, rule.packSize].filter(Boolean).join(' | ')
}

const onSelectDodRule = () => {
  if (!form.value.dodRuleId) return
  const rule = dodRules.value.find(r => r.id === form.value.dodRuleId)
  if (!rule) return
  if (!form.value.shelfLife || form.value.shelfLife === '') {
    form.value.shelfLife = rule.durabilityDays ?? rule.disposalDays ?? rule.shelfLifeDays
  }
  if (!form.value.packType && rule.packType) {
    form.value.packType = rule.packType
  }
}

const fetchDodRules = async () => {
  try {
    const res = await $fetch(`${apiBase}/DodRules`)
    dodRules.value = res || []
  } catch (err) {
    console.error('Lỗi tải danh sách DOD Rules:', err)
  }
}

onMounted(async () => {
  await Promise.all([fetchKhoHangs(), fetchDodRules()])
})

const fetchKhoHangs = async () => {
  try {
    const res = await $fetch(`${apiBase}/Khohangs`)
    khohangs.value = res || []
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải danh sách kho hàng')
  }
}

const fetchSanphamData = async () => {
  if (!selectedKhohangId.value) return
  loadingData.value = true
  try {
    const res = await $fetch(`${apiBase}/Sanphams/ByKhohang/${selectedKhohangId.value}`)
    sanPhams.value = res || []
    resetForm()
  } catch (err) {
    console.error(err)
    alert('Lỗi khi tải danh sách sản phẩm')
  } finally {
    loadingData.value = false
  }
}

const resetForm = async () => {
  form.value = { ...defaultForm, loaiSanPham: activeTab.value }
  isEditing.value = false
  editingId.value = null
}

const editItem = async (item) => {
  isEditing.value = true
  editingId.value = item.id
  form.value = {
    ...defaultForm,
    ...item
  }
}

const parseOptionalInt = (val) => {
  if (val === '' || val === null || val === undefined) return null
  const num = Number(val)
  if (Number.isNaN(num)) return null
  return Math.trunc(num)
}

const parseOptionalDecimal = (val) => {
  if (val === '' || val === null || val === undefined) return null
  if (typeof val === 'number') return Number.isNaN(val) ? null : val
  const match = String(val).replace(',', '.').match(/\d+(?:\.\d+)?/)
  if (!match) return null
  const num = Number(match[0])
  return Number.isNaN(num) ? null : num
}

const parseBoolFlag = (val) => {
  if (typeof val === 'boolean') return val
  if (typeof val === 'number') return val > 0
  const s = String(val ?? '').trim().toLowerCase()
  return ['x', '1', 'true', 'yes', 'có', 'co', '✓', 'checked'].includes(s)
}

const saveItem = async () => {
  if (!selectedKhohangId.value) {
    alert('Vui lòng chọn kho hàng trước!')
    return
  }

  saving.value = true
  
  const isTP = activeTab.value === 'Thành phẩm'
  const payload = {
    id: isEditing.value ? editingId.value : undefined,
    maSanPham: form.value.maSanPham,
    tenSanPham: form.value.tenSanPham,
    packType: isTP && form.value.packType ? String(form.value.packType).trim() : null,
    packSize: isTP && form.value.packSize ? String(form.value.packSize).trim() : null,
    dinhLuong: parseOptionalInt(form.value.dinhLuong),
    donViTinh: form.value.donViTinh ? String(form.value.donViTinh).trim() : null,
    shelfLife: isTP ? parseOptionalInt(form.value.shelfLife) : null,
    shelfLifeMonths: null,
    blockStacking: isTP ? parseOptionalDecimal(form.value.blockStacking) : null,
    isCanTet: isTP ? Boolean(form.value.isCanTet) : false,
    isPetCore: isTP ? Boolean(form.value.isPetCore) : false,
    dodRuleId: isTP ? parseOptionalInt(form.value.dodRuleId) : null,
    khohangId: selectedKhohangId.value,
    loaiSanPham: form.value.loaiSanPham,
    maVo: null,
    tenVo: null,
    donViTinhVo: null
  }

  try {
    if (isEditing.value) {
      await $fetch(`${apiBase}/Sanphams/${editingId.value}`, {
        method: 'PUT',
        body: payload
      })
    } else {
      await $fetch(`${apiBase}/Sanphams`, {
        method: 'POST',
        body: payload
      })
    }
    await fetchSanphamData()
  } catch (err) {
    console.error(err)
    if (err.data && err.data.message) {
      alert(err.data.message)
    } else {
      alert('Lỗi khi lưu dữ liệu!')
    }
  } finally {
    saving.value = false
  }
}

const deleteItem = async (id) => {
  if (!await confirm(tabMeta.value.deleteConfirm)) return
  try {
    await $fetch(`${apiBase}/Sanphams/${id}`, {
      method: 'DELETE'
    })
    await fetchSanphamData()
  } catch (err) {
    console.error(err)
    alert('Lỗi khi xóa dữ liệu!')
  }
}

const exportExcel = async () => {
  if (!selectedKhohangId.value) {
    alert('Vui lòng chọn kho hàng trước!')
    return
  }
  
  const dataToExport = filteredDisplaySanPhams.value.map((item, index) => {
    if (activeTab.value === 'Thành phẩm') {
      return {
        'STT': index + 1,
        'Mã Sản Phẩm': item.maSanPham,
        'Tên Sản Phẩm': item.tenSanPham,
        'Type': item.packType || '',
        'Size': item.packSize || '',
        'Định Lượng (PC/PL)': item.dinhLuong ?? '',
        'Đơn Vị Tính': item.donViTinh || '',
        'Shelf Life (Ngày)': item.shelfLife ?? '',
        'Block Stacking': item.blockStacking ?? '',
        'CAN TẾT': item.isCanTet ? 'X' : '',
        'PET 390/600/1.5L/2.25L': item.isPetCore ? 'X' : '',
        'Nhóm DOD Rule': getDodRuleDisplay(item),
        'Loại Sản Phẩm': item.loaiSanPham
      };
    }
    return {
      'STT': index + 1,
      [tabMeta.value.codeLabel]: item.maSanPham,
      [tabMeta.value.nameLabel]: item.tenSanPham,
      'Định Lượng (CS/PL)': item.dinhLuong ?? '',
      'Đơn Vị Tính': item.donViTinh || '',
      'Loại Sản Phẩm': item.loaiSanPham
    };
  })
  
  if (dataToExport.length === 0) {
    if (activeTab.value === 'Thành phẩm') {
      dataToExport.push({
        'STT': '',
        'Mã Sản Phẩm': '',
        'Tên Sản Phẩm': '',
        'Type': '',
        'Size': '',
        'Định Lượng (PC/PL)': '',
        'Đơn Vị Tính': '',
        'Shelf Life (Ngày)': '',
        'Block Stacking': '',
        'CAN TẾT': '',
        'PET 390/600/1.5L/2.25L': '',
        'Nhóm DOD Rule': '',
        'Loại Sản Phẩm': activeTab.value
      })
    } else {
      dataToExport.push({
        'STT': '',
        [tabMeta.value.codeLabel]: '',
        [tabMeta.value.nameLabel]: '',
        'Định Lượng (CS/PL)': '',
        'Đơn Vị Tính': '',
        'Loại Sản Phẩm': activeTab.value
      })
    }
  }

  const ws = XLSX.utils.json_to_sheet(dataToExport)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, tabMeta.value.sheetName)
  
  const khoName = khohangs.value.find(k => k.id === selectedKhohangId.value)?.tenKho || 'Kho'
  XLSX.writeFile(wb, `${tabMeta.value.filePrefix}_${khoName}.xlsx`)
}

const triggerUpload = async () => {
  if (!selectedKhohangId.value) {
    alert('Vui lòng chọn kho hàng trước!')
    return
  }
  fileInput.value.click()
}

const handleFileUpload = async (event) => {
  const file = event.target.files[0]
  if (!file) return

  const reader = new FileReader()
  reader.onload = async (e) => {
    try {
      const data = new Uint8Array(e.target.result)
      const workbook = XLSX.read(data, { type: 'array' })
      const firstSheetName = workbook.SheetNames[0]
      const worksheet = workbook.Sheets[firstSheetName]
      const jsonData = XLSX.utils.sheet_to_json(worksheet)

      let successCount = 0
      let updateCount = 0
      let errorCount = 0
      saving.value = true

      const getColumnValue = (row, aliases) => {
        const keys = Object.keys(row)
        for (const alias of aliases) {
          const matchedKey = keys.find(k => k.replace(/\s+/g, ' ').trim().toLowerCase() === alias.toLowerCase())
          if (matchedKey !== undefined) {
            return { found: true, value: row[matchedKey] }
          }
        }
        return { found: false, value: undefined }
      }

      for (const row of jsonData) {
        const rawMaSanPham = activeTab.value === 'Vỏ'
          ? getColumnValue(row, ['Mã Vỏ', 'MaVo', 'Mã Sản Phẩm', 'Ma San Pham', 'MaSanPham']).value
          : activeTab.value === 'Pallet'
            ? getColumnValue(row, ['Mã Pallet', 'MaPallet', 'Mã Sản Phẩm', 'Ma San Pham', 'MaSanPham']).value
            : getColumnValue(row, ['Mã Sản Phẩm', 'Ma San Pham', 'MaSanPham', 'SAP Code']).value
        const rawTenSanPham = activeTab.value === 'Vỏ'
          ? getColumnValue(row, ['Tên Vỏ', 'TenVo', 'Tên Sản Phẩm', 'Ten San Pham', 'TenSanPham']).value
          : activeTab.value === 'Pallet'
            ? getColumnValue(row, ['Tên Pallet', 'TenPallet', 'Tên Sản Phẩm', 'Ten San Pham', 'TenSanPham']).value
            : getColumnValue(row, ['Tên Sản Phẩm', 'Ten San Pham', 'TenSanPham', 'Material Description']).value
        const packTypeCol = getColumnValue(row, ['Type', 'Pack Type', 'PackType', 'Loại bao bì'])
        const packSizeCol = getColumnValue(row, ['Size', 'Pack Size', 'PackSize', 'Dung tích'])
        const dinhLuongCol = getColumnValue(row, ['Định Lượng (PC/PL)', 'Định Lượng (CS/PL)', 'Định Lượng', 'PC/PL', 'DinhLuong'])
        const donViTinhCol = getColumnValue(row, ['Đơn Vị Tính', 'Đơn vị tính', 'Don Vi Tinh', 'ĐVT', 'DVT', 'DonViTinh'])
        const shelfLifeCol = getColumnValue(row, ['Shelf Life (Ngày)', 'Shelf Life', 'Shelf life', 'ShelfLife', 'Seft Life (Ngày)', 'Seft Life', 'Self Life (Ngày)', 'Self Life'])
        const blockStackingCol = getColumnValue(row, ['Block Stacking', 'Bolck Stacking', 'BlockStacking', 'Số tầng xếp'])
        const isCanTetCol = getColumnValue(row, ['CAN TẾT', 'Can Tết', 'Can Tet', 'IsCanTet'])
        const isPetCoreCol = getColumnValue(row, ['PET 390/600/1.5L/2.25L', 'PET 390ml, 600ml, 1.5L, 2.25L for Coke, Sprite, Fanta Orange', 'PET Chính', 'IsPetCore'])
        const dodRuleCol = getColumnValue(row, ['Nhóm DOD Rule', 'DOD Rule', 'DodRule', 'DOD RULE'])

        if (!rawMaSanPham || !rawTenSanPham) continue // Bỏ qua nếu thiếu dữ liệu bắt buộc

        const maSanPham = String(rawMaSanPham).trim()
        const tenSanPham = String(rawTenSanPham).trim()

        if (maSanPham === '' || tenSanPham === '') continue

        const existingItem = sanPhams.value.find(s => s.maSanPham.trim().toLowerCase() === maSanPham.toLowerCase())
        const isTP = activeTab.value === 'Thành phẩm'

        const packType = !isTP
          ? null
          : (packTypeCol.found ? (String(packTypeCol.value ?? '').trim() || null) : (existingItem?.packType ?? null))

        const packSize = !isTP
          ? null
          : (packSizeCol.found ? (String(packSizeCol.value ?? '').trim() || null) : (existingItem?.packSize ?? null))

        const dinhLuong = dinhLuongCol.found
          ? parseOptionalInt(dinhLuongCol.value)
          : (existingItem ? existingItem.dinhLuong : null)

        const rawDonViTinh = donViTinhCol.found
          ? String(donViTinhCol.value ?? '').trim()
          : (existingItem?.donViTinh || '')
        const donViTinh = rawDonViTinh ? rawDonViTinh : null

        const shelfLife = !isTP
          ? null
          : (shelfLifeCol.found
              ? parseOptionalInt(shelfLifeCol.value)
              : (existingItem ? existingItem.shelfLife : null))

        const shelfLifeMonths = null

        const blockStacking = !isTP
          ? null
          : (blockStackingCol.found
              ? parseOptionalDecimal(blockStackingCol.value)
              : (existingItem ? existingItem.blockStacking : null))

        const isCanTet = !isTP
          ? false
          : (isCanTetCol.found ? parseBoolFlag(isCanTetCol.value) : Boolean(existingItem?.isCanTet))

        const isPetCore = !isTP
          ? false
          : (isPetCoreCol.found ? parseBoolFlag(isPetCoreCol.value) : Boolean(existingItem?.isPetCore))

        let dodRuleId = !isTP
          ? null
          : (existingItem ? (existingItem.dodRuleId ?? null) : null)
        if (isTP && dodRuleCol.found) {
          const rawDod = String(dodRuleCol.value ?? '').trim()
          if (!rawDod) {
            dodRuleId = null
          } else {
            const matchedRule = dodRules.value.find(r => {
              const disp = [r.ruleName, r.packType, r.packSize].filter(Boolean).join(' | ').toLowerCase()
              return String(r.id) === rawDod || disp === rawDod.toLowerCase() || formatDodRuleOption(r).toLowerCase() === rawDod.toLowerCase()
            })
            if (matchedRule) dodRuleId = matchedRule.id
          }
        }

        const loaiSanPham = existingItem ? existingItem.loaiSanPham : activeTab.value

        if (existingItem) {
          const updatePayload = {
            id: existingItem.id,
            maSanPham: maSanPham,
            tenSanPham: tenSanPham,
            packType: packType,
            packSize: packSize,
            dinhLuong: dinhLuong,
            donViTinh: donViTinh,
            shelfLife: shelfLife,
            shelfLifeMonths: shelfLifeMonths,
            blockStacking: blockStacking,
            isCanTet: isCanTet,
            isPetCore: isPetCore,
            dodRuleId: dodRuleId,
            khohangId: selectedKhohangId.value,
            loaiSanPham: loaiSanPham,
            maVo: null,
            tenVo: null,
            donViTinhVo: null
          }
          try {
            await $fetch(`${apiBase}/Sanphams/${existingItem.id}`, {
              method: 'PUT',
              body: updatePayload
            })
            updateCount++
          } catch (putErr) {
            console.error('Lỗi khi cập nhật sản phẩm:', updatePayload.maSanPham, putErr)
            errorCount++
          }
        } else {
          const payload = {
            maSanPham: maSanPham,
            tenSanPham: tenSanPham,
            packType: packType,
            packSize: packSize,
            dinhLuong: dinhLuong,
            donViTinh: donViTinh,
            shelfLife: shelfLife,
            shelfLifeMonths: shelfLifeMonths,
            blockStacking: blockStacking,
            isCanTet: isCanTet,
            isPetCore: isPetCore,
            dodRuleId: dodRuleId,
            khohangId: selectedKhohangId.value,
            loaiSanPham: loaiSanPham,
            maVo: null,
            tenVo: null,
            donViTinhVo: null
          }

          try {
            await $fetch(`${apiBase}/Sanphams`, {
              method: 'POST',
              body: payload
            })
            successCount++
          } catch (postErr) {
            console.error('Lỗi khi thêm sản phẩm:', payload.maSanPham, postErr)
            errorCount++
          }
        }
      }

      await fetchSanphamData()
      alert(`Upload hoàn tất!\n- Thêm mới: ${successCount} sản phẩm.\n- Cập nhật (Đã có sẵn): ${updateCount} sản phẩm.\n- Lỗi: ${errorCount} sản phẩm.`)
    } catch (err) {
      console.error(err)
      alert('Lỗi khi đọc file Excel!')
    } finally {
      saving.value = false
      event.target.value = '' // Reset input
    }
  }
  reader.readAsArrayBuffer(file)
}
</script>

<style scoped>
.custom-scrollbar::-webkit-scrollbar {
  width: 6px;
  height: 6px;
}
.custom-scrollbar::-webkit-scrollbar-track {
  background: #f1f5f9;
  border-radius: 4px;
}
.custom-scrollbar::-webkit-scrollbar-thumb {
  background: #cbd5e1;
  border-radius: 4px;
}
.custom-scrollbar::-webkit-scrollbar-thumb:hover {
  background: #94a3b8;
}
</style>
