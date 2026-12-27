<template>
  <div v-if="files && files.length > 0" class="flex flex-wrap gap-2 mt-2">
    <div
      v-for="(att, fIdx) in files"
      :key="att.id"
      class="inline-flex items-center gap-2 pl-1.5 pr-2 py-1 rounded-lg bg-white border border-slate-200 shadow-sm max-w-full"
    >
      <button
        v-if="att.isImage && att.previewUrl"
        type="button"
        @click="$emit('preview', att)"
        class="w-8 h-8 rounded overflow-hidden shrink-0 border border-slate-200 focus:outline-none focus:ring-2 focus:ring-blue-500"
        title="Xem ảnh"
      >
        <img :src="att.previewUrl" :alt="att.name" class="w-full h-full object-cover">
      </button>
      <div
        v-else
        class="w-8 h-8 rounded bg-red-50 border border-red-200 text-red-600 flex items-center justify-center shrink-0 text-[10px] font-bold"
      >
        PDF
      </div>

      <div class="min-w-0 max-w-[160px] sm:max-w-[200px]">
        <p class="text-xs font-medium text-slate-700 truncate" :title="att.name">{{ att.name }}</p>
        <p class="text-[10px] text-slate-400">{{ formatSize(att.size) }}</p>
      </div>

      <button
        type="button"
        @click="$emit('remove', fIdx)"
        class="p-1 text-slate-400 hover:text-red-500 hover:bg-red-50 rounded transition-colors shrink-0"
        title="Xóa tệp đính kèm"
        aria-label="Xóa tệp đính kèm"
      >
        <svg xmlns="http://www.w3.org/2000/svg" class="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
        </svg>
      </button>
    </div>
  </div>
</template>

<script setup>
defineProps({
  files: {
    type: Array,
    default: () => []
  }
})

defineEmits(['remove', 'preview'])

const formatSize = (bytes) => {
  if (!bytes || bytes < 1024) return `${bytes || 0} B`
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`
  return `${(bytes / (1024 * 1024)).toFixed(2)} MB`
}
</script>
