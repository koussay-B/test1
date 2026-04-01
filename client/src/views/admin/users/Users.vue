<template>

  <!-- ── Add Employee Sheet ───────────────────────────────────────── -->
  <AddEmployeeSheet
    v-model:open="isAddOpen"
    @invited="fetchCurrentPage"
  />

  <!-- ── User Detail Sheet ────────────────────────────────────────── -->
  <Sheet v-model:open="isDetailOpen">
    <SheetContent class="sm:max-w-sm overflow-y-auto p-0" side="right">
      <template v-if="selectedUser">

        <!-- Hero -->
        <div class="px-6 pt-8 pb-6 border-b border-border">
          <div class="flex justify-center mb-4">
            <div
              class="w-20 h-20 rounded-2xl flex items-center justify-center text-2xl font-black shadow-sm"
              :class="getRoleAvatarStyles(selectedUser.role)"
            >
              {{ selectedUser.initials }}
            </div>
          </div>
          <div class="text-center space-y-2">
            <h2 class="text-xl font-black text-foreground">{{ selectedUser.name }}</h2>
            <div class="flex items-center justify-center gap-2 flex-wrap">
              <span
                :class="getRoleChipStyles(selectedUser.role)"
                class="text-[10px] font-bold uppercase tracking-wide px-2.5 py-1 rounded-md"
              >
                {{ t(`users.roles.${selectedUser.role.charAt(0).toLowerCase() + selectedUser.role.slice(1)}`) }}
              </span>
              <span
                class="flex items-center gap-1.5 text-xs font-semibold"
                :class="selectedUser.active ? 'text-emerald-600' : 'text-muted-foreground'"
              >
                <span
                  class="w-1.5 h-1.5 rounded-full"
                  :class="selectedUser.active ? 'bg-emerald-500' : 'bg-muted-foreground'"
                />
                {{ selectedUser.active ? t('common.active') : t('common.inactive') }}
              </span>
            </div>
          </div>
        </div>

        <!-- Body -->
        <div class="px-6 py-5 space-y-6">

          <!-- Contact -->
          <div>
            <p class="text-[10px] font-bold uppercase tracking-widest text-muted-foreground mb-3">
              {{ t('users.contact') }}
            </p>
            <div class="space-y-2.5">
              <div class="flex items-center gap-3 text-sm">
                <Mail class="w-4 h-4 text-muted-foreground shrink-0" />
                <span class="text-foreground font-medium truncate">{{ selectedUser.email }}</span>
              </div>
              <div class="flex items-center gap-3 text-sm">
                <Building2 class="w-4 h-4 text-muted-foreground shrink-0" />
                <span class="text-foreground font-medium">
                  {{ selectedUser.company || t('common.noCompany') }}
                </span>
              </div>
            </div>
          </div>

          <!-- Stats -->
          <div>
            <p class="text-[10px] font-bold uppercase tracking-widest text-muted-foreground mb-3">
              {{ t('users.activity') }}
            </p>
            <div class="grid grid-cols-3 gap-2">
              <div
                v-for="s in userStats(selectedUser)"
                :key="s.label"
                class="flex flex-col items-center gap-1 p-3 rounded-xl bg-muted/30 border border-border text-center"
              >
                <span class="text-lg font-black text-foreground">{{ s.value }}</span>
                <span class="text-[10px] font-semibold uppercase tracking-wider text-muted-foreground leading-tight">
                  {{ s.label }}
                </span>
              </div>
            </div>
          </div>

          <!-- Timeline -->
          <div>
            <p class="text-[10px] font-bold uppercase tracking-widest text-muted-foreground mb-3">
              {{ t('users.timeline') }}
            </p>
            <div class="space-y-2 text-sm">
              <div class="flex justify-between">
                <span class="text-muted-foreground">{{ t('users.joined') }}</span>
                <span class="font-semibold text-foreground">Feb 22, 2026</span>
              </div>
              <div class="flex justify-between">
                <span class="text-muted-foreground">{{ t('users.lastActive') }}</span>
                <span class="font-semibold text-foreground">Today</span>
              </div>
            </div>
          </div>

          <!-- Actions -->
          <div class="space-y-2 pt-2 border-t border-border">
            <button
              class="w-full flex items-center gap-2 px-4 py-2.5 rounded-lg bg-foreground text-background text-sm font-semibold hover:bg-foreground/85 transition-colors"
            >
              <Pencil class="w-4 h-4" /> {{ t('users.editProfile') }}
            </button>
            <button
              class="w-full flex items-center gap-2 px-4 py-2.5 rounded-lg border border-border text-sm font-semibold text-foreground hover:bg-muted/50 transition-colors"
            >
              <RefreshCw class="w-4 h-4" /> {{ t('users.resetPassword') }}
            </button>
            <button
              class="w-full flex items-center gap-2 px-4 py-2.5 rounded-lg border border-red-200 dark:border-red-900 text-red-600 text-sm font-semibold hover:bg-red-50 dark:hover:bg-red-950/30 transition-colors"
              @click="isDetailOpen = false"
            >
              <Trash2 class="w-4 h-4" /> {{ t('users.deleteUser') }}
            </button>
          </div>
        </div>
      </template>
    </SheetContent>
  </Sheet>

  <!-- ── Page ──────────────────────────────────────────────────────── -->
  <div class="space-y-8">

    <div class="flex items-end justify-between">
      <div>
        <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-1.5">
          {{ t('users.subtitle') }}
        </p>
        <h1 class="text-3xl font-black tracking-tight text-foreground">{{ t('users.title') }}</h1>
      </div>
      <button
        @click="isAddOpen = true"
        class="flex items-center gap-2 px-4 py-2.5 rounded-lg bg-foreground text-background text-sm font-semibold hover:bg-foreground/85 transition-colors"
      >
        <UserPlus class="w-4 h-4" /> {{ t('users.addUser') }}
      </button>
    </div>

    <!-- Search & Filter -->
    <div class="flex flex-wrap gap-3 items-center">
      <div class="relative flex-1 min-w-[200px] max-w-sm">
        <Search class="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-muted-foreground" />
        <Input
          v-model="searchQuery"
          :placeholder="t('users.searchPlaceholder')"
          class="pl-9 h-9"
        />
      </div>
      <Select v-model="activeFilter">
        <SelectTrigger class="w-[180px] h-9">
          <SelectValue :placeholder="t('users.roles.all')" />
        </SelectTrigger>
        <SelectContent>
          <SelectItem value="All">{{ t('users.roles.all') }}</SelectItem>
          <SelectItem v-for="role in roles" :key="role.value" :value="role.value">
            {{ role.label }}
          </SelectItem>
        </SelectContent>
      </Select>
    </div>

    <!-- Shimmer grid -->
    <div v-if="userStore.list.isLoading" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
      <EmployeeCardShimmer v-for="i in pageSize" :key="i" />
    </div>

    <!-- Error -->
    <div
      v-else-if="userStore.list.isError"
      class="rounded-xl border border-destructive/30 bg-destructive/5 px-5 py-4 text-sm text-destructive font-medium"
    >
      {{ t('common.loadError') }}
    </div>

    <!-- Cards Grid -->
    <div v-else-if="mappedUsers.length > 0" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
      <EmployeeCard
        v-for="user in mappedUsers"
        :key="user.id"
        :employee="user"
        :show-company="true"
        @click="openDetail(user)"
      >
        <template #actions>
          <DropdownMenu>
            <DropdownMenuTrigger as-child>
              <button
                @click.stop
                class="p-1.5 rounded-lg text-muted-foreground hover:bg-muted hover:text-foreground transition-colors opacity-0 group-hover:opacity-100 focus:opacity-100 shrink-0"
              >
                <MoreHorizontal class="w-4 h-4" />
              </button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" class="w-44">
              <DropdownMenuLabel class="text-xs text-muted-foreground font-semibold">
                {{ t('common.actions') }}
              </DropdownMenuLabel>
              <DropdownMenuSeparator />
              <DropdownMenuItem class="gap-2 cursor-pointer" @click="openDetail(user)">
                <Eye class="w-3.5 h-3.5" /> {{ t('users.viewProfile') }}
              </DropdownMenuItem>
              <DropdownMenuItem class="gap-2 cursor-pointer">
                <Pencil class="w-3.5 h-3.5" /> {{ t('common.edit') }}
              </DropdownMenuItem>
              <DropdownMenuItem class="gap-2 cursor-pointer">
                <RefreshCw class="w-3.5 h-3.5" /> {{ t('users.resetPassword') }}
              </DropdownMenuItem>
              <DropdownMenuSeparator />
              <DropdownMenuItem
                class="gap-2 cursor-pointer text-red-600 focus:text-red-600 focus:bg-red-50 dark:focus:bg-red-950/30"
              >
                <Trash2 class="w-3.5 h-3.5" /> {{ t('common.delete') }}
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        </template>
      </EmployeeCard>
    </div>

    <!-- Empty state -->
    <EmptyData
      v-else-if="userStore.list.hasData"
      :icon="UsersIcon"
      :title="t('users.emptyTitle')"
      :description="t('users.emptyDesc')"
    >
      <button
        v-if="searchQuery || activeFilter !== 'All'"
        @click="clearFilters"
        class="flex items-center gap-2 px-4 py-2 rounded-lg border border-border text-sm font-semibold text-foreground hover:bg-muted/50 transition-colors"
      >
        <X class="w-3.5 h-3.5" /> {{ t('common.clearFilters') }}
      </button>
    </EmptyData>

    <!-- Footer: 3-column — count | paginator | size-select -->
    <div
      v-if="userStore.list.hasData && userStore.list.meta"
      class="grid grid-cols-3 items-center gap-2"
    >
      <!-- Left: record count -->
      <p class="text-xs text-muted-foreground">
        {{ t('common.showing') }} {{ mappedUsers.length }}
        {{ t('common.of') }} {{ userStore.list.meta.totalCount }}
        {{ t('users.title').toLowerCase() }}
      </p>

      <!-- Center: paginator -->
      <div class="flex justify-center">
        <AppPaginator
          v-if="userStore.list.meta.totalPages > 1"
          :page="userStore.list.meta.currentPage"
          :pages="userStore.list.meta.totalPages"
          @page-change="currentPage = $event"
        />
      </div>

      <!-- Right: page-size select -->
      <div class="flex justify-end">
        <Select
          :model-value="String(pageSize)"
          @update:model-value="(v) => { if (v) { pageSize = parseInt(v as string); resetPage() } }"
        >
          <SelectTrigger
            class="h-8 w-[110px] text-xs font-semibold bg-background border-border hover:border-foreground/30 transition-colors"
          >
            <SelectValue />
          </SelectTrigger>
          <SelectContent>
            <SelectItem v-for="s in PAGE_SIZES" :key="s" :value="String(s)">
              {{ s }} {{ t('pagination.perPage') }}
            </SelectItem>
          </SelectContent>
        </Select>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { watchDebounced } from '@vueuse/core'
import { Input } from '@/components/ui/input'
import { Sheet, SheetContent } from '@/components/ui/sheet'
import { DropdownMenu, DropdownMenuTrigger, DropdownMenuContent, DropdownMenuItem, DropdownMenuLabel, DropdownMenuSeparator } from '@/components/ui/dropdown-menu'
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select'
import AppPaginator    from '@/components/common/AppPaginator.vue'
import EmptyData       from '@/components/common/EmptyData.vue'
import EmployeeCard, { type EmployeeCardData } from '@/components/employee/EmployeeCard.vue'
import EmployeeCardShimmer from '@/components/employee/EmployeeCardShimmer.vue'
import AddEmployeeSheet    from '@/components/company/AddEmployeeSheet.vue'
import { useLocale }    from '@/composables/useLocale'
import { useTableQuery, VALID_SIZES as PAGE_SIZES } from '@/composables/useTableQuery'
import { useUserStore } from '@/store/userStore'
import type { UserListItem } from '@utils/models'
import {
  UserPlus, Users as UsersIcon, Mail, Building2, Pencil,
  Trash2, Search, MoreHorizontal, Eye, RefreshCw, X,
} from 'lucide-vue-next'
import { UserRole, getRoleAvatarStyles, getRoleChipStyles } from '@/utils/roles'

const { t } = useLocale()
const { page: currentPage, size: pageSize, search: searchQuery, filter: activeFilter, resetPage } = useTableQuery()
const userStore = useUserStore()

interface AppUser extends EmployeeCardData {
  role: UserRole
  company: string
}

function toCardData(u: UserListItem): AppUser {
  return {
    id:       u.id,
    name:     u.userName,
    email:    u.email,
    initials: u.userName.split(' ').filter(Boolean).map(n => n[0]).join('').toUpperCase().slice(0, 2),
    role:     u.role as UserRole,
    active:   u.isActive,
    imageUrl: u.imageUrl,
    company:  u.companyName ?? '',
  }
}

const mappedUsers = computed<AppUser[]>(() => userStore.list.currentItems.map(toCardData))

// ─── Role options for the filter dropdown ─────────────────────────────────

const roles = computed(() => [
  { value: UserRole.Admin,        label: t('users.roles.admin')        },
  { value: UserRole.CompanyAdmin, label: t('users.roles.companyAdmin') },
  { value: UserRole.Formateur,    label: t('users.roles.formateur')    },
  { value: UserRole.Condidat,     label: t('users.roles.condidat')     },
])

// ─── Data fetching ─────────────────────────────────────────────────────────

async function fetchCurrentPage() {
  await userStore.list.fetchPage({
    pageNumber:     currentPage.value,
    pageSize:       pageSize.value,
    search:         searchQuery.value || undefined,
    role:           activeFilter.value !== 'All' ? activeFilter.value : undefined,
    includeCompany: true,
    orderBy:        'username',
  })
}

onMounted(fetchCurrentPage)
watch([currentPage, pageSize], fetchCurrentPage)
watchDebounced(searchQuery, () => {
  if (currentPage.value > 1) resetPage()
  else fetchCurrentPage()
}, { debounce: 350 })
watch(activeFilter, () => {
  if (currentPage.value > 1) resetPage()
  else fetchCurrentPage()
})

// Clamp page if meta changes (filter applied, fewer pages available)
watch(() => userStore.list.meta?.totalPages, (max) => {
  if (max && currentPage.value > max) currentPage.value = max
})

// ─── UI state ──────────────────────────────────────────────────────────────

const isAddOpen    = ref(false)
const isDetailOpen = ref(false)
const selectedUser = ref<AppUser | null>(null)

function clearFilters() {
  searchQuery.value  = ''
  activeFilter.value = 'All'
  resetPage()
}

function openDetail(user: AppUser) {
  selectedUser.value = user
  isDetailOpen.value = true
}

function userStats(_user: AppUser) {
  return [
    { label: t('users.attempts'),  value: 0 },
    { label: t('users.passed'),    value: 0 },
    { label: t('users.campaigns'), value: 0 },
  ]
}
</script>
