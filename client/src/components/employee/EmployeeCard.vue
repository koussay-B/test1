<script setup lang="ts">
import { ref, computed } from 'vue'
import { Building2, Loader2 } from 'lucide-vue-next'
import { useLocale } from '@/composables/useLocale'
import { UserRole, getRoleAvatarStyles, getRoleChipStyles } from '@/utils/roles'

export interface EmployeeCardData {
  id: number
  name: string
  email: string
  initials: string
  role: string | UserRole
  active: boolean
  company?: string
  imageUrl?: string | null
}

const props = defineProps<{
  employee: EmployeeCardData
  showCompany?: boolean
}>()

defineEmits<{ click: [] }>()

const { t } = useLocale()

// Image loading state
const imgLoading = ref(true)
const imgError   = ref(false)
const hasImage   = computed(() => !!props.employee.imageUrl && !imgError.value)
</script>

<template>
  <div
    @click="$emit('click')"
    class="p-5 rounded-xl border border-border bg-secondary hover:border-primary/30 hover:shadow-sm transition-all flex flex-col group cursor-pointer"
  >
    <!-- Header: avatar + name/email + actions slot -->
    <div class="flex justify-between items-start mb-4 gap-3">
      <div class="flex items-center gap-3 min-w-0">

        <!-- Avatar: image with spinner/error fallback, or coloured initials -->
        <div
          class="w-10 h-10 rounded-full flex items-center justify-center shrink-0 overflow-hidden relative"
          :class="!hasImage ? getRoleAvatarStyles(employee.role) : 'bg-muted border border-border'"
        >
          <template v-if="hasImage">
            <span v-if="imgLoading" class="absolute inset-0 flex items-center justify-center">
              <Loader2 class="w-4 h-4 text-muted-foreground animate-spin" />
            </span>
            <img
              :src="employee.imageUrl!"
              :alt="employee.name"
              class="w-full h-full object-cover transition-opacity duration-200"
              :class="imgLoading ? 'opacity-0' : 'opacity-100'"
              @load="imgLoading = false"
              @error="imgError = true"
            />
          </template>
          <span v-else class="text-sm font-black">{{ employee.initials }}</span>
        </div>

        <!-- Name + email -->
        <div class="min-w-0">
          <h3 class="font-bold text-foreground truncate">{{ employee.name }}</h3>
          <p class="text-xs text-muted-foreground truncate">{{ employee.email }}</p>
        </div>
      </div>

      <!-- Dropdown injected by parent -->
      <slot name="actions" />
    </div>

    <!-- Footer: role chip | company (optional) | active status -->
    <div class="mt-auto pt-3 border-t border-border/60">
      <div class="flex items-center justify-between gap-2 flex-wrap">

        <span :class="getRoleChipStyles(employee.role)" class="text-[10px] font-bold uppercase tracking-wide px-2 py-1 rounded-md shrink-0">
          {{ t(`users.roles.${employee.role.charAt(0).toLowerCase() + employee.role.slice(1)}`) }}
        </span>

        <!-- Company — only in admin view -->
        <span
          v-if="showCompany && employee.company"
          class="flex items-center gap-1 text-xs text-muted-foreground truncate min-w-0"
        >
          <Building2 class="w-3 h-3 shrink-0" />
          <span class="truncate">{{ employee.company }}</span>
        </span>

        <!-- Active indicator -->
        <div class="flex items-center gap-1.5 shrink-0 ms-auto">
          <span
            class="w-1.5 h-1.5 rounded-full"
            :class="employee.active ? 'bg-emerald-500' : 'bg-muted-foreground/40'"
          />
          <span
            class="text-xs font-medium"
            :class="employee.active ? 'text-emerald-700 dark:text-emerald-400' : 'text-muted-foreground'"
          >
            {{ employee.active ? t('common.active') : t('common.inactive') }}
          </span>
        </div>

      </div>
    </div>
  </div>
</template>
