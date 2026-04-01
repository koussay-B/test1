<script setup lang="ts">
import type { HTMLAttributes } from 'vue'
import { cn } from '@/lib/utils'

const props = defineProps<{
  class?: HTMLAttributes['class']
  isActive?: boolean
  href?: string
}>()

const emit = defineEmits<{ click: [e: MouseEvent] }>()
</script>

<template>
  <a
    :href="href ?? '#'"
    :aria-current="isActive ? 'page' : undefined"
    :class="cn(
      'inline-flex items-center justify-center rounded-lg text-sm font-semibold h-9 w-9 transition-colors',
      isActive
        ? 'bg-foreground text-background shadow-sm'
        : 'text-foreground hover:bg-muted',
      props.class,
    )"
    @click="emit('click', $event)"
  >
    <slot />
  </a>
</template>
