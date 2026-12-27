<template>
  <div class="inline-flex items-center gap-1.5 shrink-0">
    <!-- Hidden file input for mobile/tablet camera capture -->
    <input
      v-if="isMobileOrTablet"
      ref="cameraInputRef"
      type="file"
      accept="image/*"
      capture="environment"
      class="hidden"
      @change="handleFileChange"
    >
    <!-- Hidden file input for file picker (images + PDF) -->
    <input
      ref="fileInputRef"
      type="file"
      accept="image/*,application/pdf,.pdf"
      multiple
      class="hidden"
      @change="handleFileChange"
    >

    <!-- Mobile & Tablet: Camera button + Paperclip button -->
    <template v-if="isMobileOrTablet">
      <button
        type="button"
        @click="openCamera"
        class="inline-flex items-center justify-center h-[42px] w-[42px] rounded-lg border border-blue-200 bg-blue-50 text-blue-600 hover:bg-blue-100 active:bg-blue-200 transition-colors"
        title="Chụp ảnh chứng từ bằng camera"
        aria-label="Chụp ảnh chứng từ bằng camera"
      >
        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
          <path stroke-linecap="round" stroke-linejoin="round" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
        </svg>
      </button>
      <button
        type="button"
        @click="openFilePicker"
        class="relative inline-flex items-center justify-center h-[42px] px-2.5 rounded-lg border border-slate-300 bg-white text-slate-700 hover:bg-slate-100 active:bg-slate-200 transition-colors"
        title="Đính kèm ảnh hoặc file PDF"
        aria-label="Đính kèm ảnh hoặc file PDF"
      >
        <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
        </svg>
        <span
          v-if="count > 0"
          class="absolute -top-1.5 -right-1.5 min-w-[18px] h-[18px] px-1 rounded-full bg-blue-600 text-white text-[10px] font-bold flex items-center justify-center"
        >
          {{ count }}
        </span>
      </button>
    </template>

    <!-- Desktop: Single Attach button (paperclip) -->
    <template v-else>
      <button
        type="button"
        @click="openFilePicker"
        class="relative inline-flex items-center gap-1.5 h-[42px] px-3 rounded-lg border border-slate-300 bg-white text-slate-700 hover:bg-blue-50 hover:border-blue-400 hover:text-blue-700 transition-colors text-xs font-semibold whitespace-nowrap"
        title="Đính kèm ảnh hoặc file PDF"
        aria-label="Đính kèm ảnh hoặc file PDF"
      >
        <svg xmlns="http://www.w3.org/2000/svg" class="h-4 w-4 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
        </svg>
        <span>Đính kèm</span>
        <span
          v-if="count > 0"
          class="ml-0.5 min-w-[18px] h-[18px] px-1 rounded-full bg-blue-600 text-white text-[10px] font-bold flex items-center justify-center"
        >
          {{ count }}
        </span>
      </button>
    </template>
  </div>
</template>

<script setup>
import { ref } from 'vue'

defineProps({
  isMobileOrTablet: {
    type: Boolean,
    default: false
  },
  count: {
    type: Number,
    default: 0
  }
})

const emit = defineEmits(['files-selected'])

const cameraInputRef = ref(null)
const fileInputRef = ref(null)

const openCamera = () => {
  cameraInputRef.value?.click()
}

const openFilePicker = () => {
  fileInputRef.value?.click()
}

const handleFileChange = (event) => {
  const input = event.target
  if (input?.files && input.files.length > 0) {
    emit('files-selected', Array.from(input.files))
    input.value = ''
  }
}
</script>
