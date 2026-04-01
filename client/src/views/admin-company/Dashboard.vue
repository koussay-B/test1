<template>
  <div class="space-y-8">

    <!-- Header -->
    <div class="flex items-end justify-between gap-4">
      <div class="flex items-center gap-4">
        <div class="w-14 h-14 rounded-2xl border-2 border-border bg-muted flex items-center justify-center shrink-0 shadow-sm">
          <span class="text-2xl font-black text-foreground">{{ company.name.charAt(0) }}</span>
        </div>
        <div>
          <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-0.5">{{ t('companyPanel.dashboard.overview') }}</p>
          <h1 class="text-3xl font-black tracking-tight text-foreground">{{ company.name }}</h1>
          <p class="text-sm text-muted-foreground mt-0.5">{{ company.industry }}</p>
        </div>
      </div>
      <span class="text-sm text-muted-foreground pb-1 shrink-0">{{ today }}</span>
    </div>

    <!-- Stats Strip -->
    <div class="grid grid-cols-2 lg:grid-cols-4 border-y border-border divide-y lg:divide-y-0 lg:divide-x divide-border">
      <div v-for="stat in stats" :key="stat.label" class="px-6 py-7">
        <div class="flex items-center gap-2 mb-3">
          <component :is="stat.icon" class="w-3.5 h-3.5 text-muted-foreground" />
          <span class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ stat.label }}</span>
        </div>
        <div class="text-4xl font-black text-foreground tracking-tight">{{ stat.value }}</div>
        <p class="text-xs mt-2 font-medium" :class="stat.trendUp ? 'text-emerald-600 dark:text-emerald-400' : 'text-amber-600 dark:text-amber-400'">
          {{ stat.trend }}
        </p>
      </div>
    </div>

    <!-- Two columns -->
    <div class="grid grid-cols-1 lg:grid-cols-2 gap-10">

      <!-- Recent Employees -->
      <div>
        <div class="flex items-center justify-between mb-5">
          <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground">{{ t('companyPanel.dashboard.recentEmployees') }}</h2>
          <router-link to="/company/employees" class="flex items-center gap-1 text-xs text-muted-foreground hover:text-foreground transition-colors font-medium">
            {{ t('companyPanel.dashboard.viewAll') }} <ArrowRight class="w-3 h-3" />
          </router-link>
        </div>

        <div v-if="userStore.list.isLoading && !userStore.list.currentItems.length" class="space-y-3">
          <div v-for="i in 5" :key="i" class="flex items-center gap-3.5 py-3.5 -mx-3 px-3">
            <Skeleton class="w-8 h-8 rounded-full shrink-0" />
            <div class="flex-1 space-y-2">
              <Skeleton class="h-3 w-1/2" />
              <Skeleton class="h-2 w-3/4" />
            </div>
          </div>
        </div>

        <div v-else class="divide-y divide-border">
          <div
            v-for="emp in recentEmployees"
            :key="emp.id"
            class="flex items-center gap-3.5 py-3.5 hover:bg-muted/30 -mx-3 px-3 rounded-lg transition-colors"
          >
            <div class="w-8 h-8 rounded-full bg-muted border border-border flex items-center justify-center shrink-0 overflow-hidden relative">
              <img v-if="emp.imageUrl" :src="emp.imageUrl" class="w-full h-full object-cover" />
              <span v-else class="text-foreground font-bold text-xs">{{ emp.initials }}</span>
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-foreground truncate">{{ emp.name }}</p>
              <p class="text-xs text-muted-foreground truncate">{{ emp.email }}</p>
            </div>
            <span :class="getRoleChipStyles(emp.role)" class="text-[10px] font-bold uppercase tracking-wide px-2 py-0.5 rounded-md shrink-0">
              {{ t(`users.roles.${emp.role.charAt(0).toLowerCase() + emp.role.slice(1)}`) }}
            </span>
          </div>
          <p v-if="!recentEmployees.length && !userStore.list.isLoading" class="text-xs text-muted-foreground py-4 italic">{{ t('common.noData') }}</p>
        </div>
      </div>

      <!-- Recent Campaigns -->
      <div>
        <div class="flex items-center justify-between mb-5">
          <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground">{{ t('companyPanel.dashboard.recentCampaigns') }}</h2>
          <router-link to="/company/tests" class="flex items-center gap-1 text-xs text-muted-foreground hover:text-foreground transition-colors font-medium">
            {{ t('companyPanel.dashboard.viewAll') }} <ArrowRight class="w-3 h-3" />
          </router-link>
        </div>
        <div class="divide-y divide-border">
          <div
            v-for="campaign in recentCampaigns"
            :key="campaign.id"
            class="flex items-center gap-3.5 py-3.5 hover:bg-muted/30 -mx-3 px-3 rounded-lg transition-colors"
          >
            <div class="w-8 h-8 rounded-lg bg-primary/10 text-primary flex items-center justify-center shrink-0">
              <ClipboardList class="w-4 h-4" />
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-foreground truncate">{{ campaign.name }}</p>
              <p class="text-xs text-muted-foreground">{{ campaign.candidates }} {{ t('companyPanel.dashboard.candidates') }}</p>
            </div>
            <span :class="statusChip(campaign.status)" class="text-[10px] font-bold uppercase tracking-wide px-2 py-0.5 rounded-md shrink-0">
              {{ campaign.status }}
            </span>
          </div>
        </div>
      </div>

    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useLocale } from '@/composables/useLocale'
import { useUserStore } from '@/store/userStore'
import { Skeleton } from '@/components/ui/skeleton'
import { ArrowRight, Users, ClipboardList, BarChart3 } from 'lucide-vue-next'
import { UserRole, getRoleChipStyles } from '@/utils/roles'

const { t } = useLocale()
const userStore = useUserStore()

onMounted(() => {
  // Fetch first 5 users. Backend filters by company for CompanyAdmin.
  userStore.list.fetchPage({ pageSize: 5, pageNumber: 1, orderBy: 'username', includeCompany: false })
})

const today = new Date().toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' })

const company = { name: 'TechCorp', industry: 'Technology' }

const stats = computed(() => [
  { label: t('companyPanel.dashboard.stats.members'),         value: userStore.list.meta?.totalCount.toString() || '...',  trend: '+3 this month',  trendUp: true,  icon: Users },
  { label: t('companyPanel.dashboard.stats.formateurs'),      value: '6',   trend: '2 active now',   trendUp: true,  icon: Users },
  { label: t('companyPanel.dashboard.stats.activeCampaigns'), value: '4',   trend: '1 closing soon', trendUp: false, icon: ClipboardList },
  { label: t('companyPanel.dashboard.stats.passRate'),        value: '78%', trend: '+4% vs last mo', trendUp: true,  icon: BarChart3 },
])

const recentEmployees = computed(() => userStore.list.currentItems.slice(0, 5).map(u => ({
  id: u.id,
  name: u.userName,
  email: u.email,
  initials: u.userName.split(' ').filter(Boolean).map(n => n[0]).join('').toUpperCase().slice(0, 2),
  role: u.role as UserRole,
  imageUrl: u.imageUrl
})))

const recentCampaigns = [
  { id: 1, name: 'Frontend Basics Q1',  candidates: 12, status: 'Active' },
  { id: 2, name: 'Vue 3 Assessment',    candidates: 8,  status: 'Active' },
  { id: 3, name: 'Node.js Evaluation',  candidates: 6,  status: 'Upcoming' },
  { id: 4, name: 'React Dev Test 2025', candidates: 15, status: 'Closed' },
  { id: 5, name: 'CSS Mastery Check',   candidates: 10, status: 'Closed' },
]

const statusChip = (status: string) => {
  switch (status) {
    case 'Active':   return 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400'
    case 'Upcoming': return 'bg-sky-100 text-sky-700 dark:bg-sky-900/40 dark:text-sky-400'
    case 'Closed':   return 'bg-muted text-muted-foreground'
    default:         return 'bg-muted text-muted-foreground'
  }
}
</script>
