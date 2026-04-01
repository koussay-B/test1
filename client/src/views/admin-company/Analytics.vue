<template>
  <div class="space-y-8">

    <!-- Header -->
    <div>
      <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-1">{{ t('companyPanel.analytics.subtitle') }}</p>
      <h1 class="text-3xl font-black tracking-tight text-foreground">{{ t('companyPanel.analytics.title') }}</h1>
    </div>

    <!-- KPI Strip -->
    <div class="grid grid-cols-2 lg:grid-cols-4 border-y border-border divide-y lg:divide-y-0 lg:divide-x divide-border">
      <div v-for="kpi in kpis" :key="kpi.label" class="px-6 py-7">
        <div class="flex items-center gap-2 mb-3">
          <component :is="kpi.icon" class="w-3.5 h-3.5 text-muted-foreground" />
          <span class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ kpi.label }}</span>
        </div>
        <div class="text-4xl font-black text-foreground tracking-tight">{{ kpi.value }}</div>
        <p class="text-xs mt-2 font-medium" :class="kpi.trendUp ? 'text-emerald-600 dark:text-emerald-400' : 'text-amber-600 dark:text-amber-400'">
          {{ kpi.trend }}
        </p>
      </div>
    </div>

    <!-- Charts Row -->
    <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">

      <!-- Attempts by Status -->
      <div class="rounded-xl border border-border bg-secondary p-6">
        <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-6">{{ t('companyPanel.analytics.attemptsByStatus') }}</h2>
        <div class="space-y-4">
          <div v-for="item in attemptsByStatus" :key="item.label" class="space-y-1.5">
            <div class="flex items-center justify-between text-xs">
              <span class="font-semibold text-foreground">{{ item.label }}</span>
              <span class="text-muted-foreground">{{ item.count }} ({{ item.pct }}%)</span>
            </div>
            <div class="h-2 rounded-full bg-muted overflow-hidden">
              <div class="h-full rounded-full transition-all duration-500" :class="item.color" :style="{ width: item.pct + '%' }"></div>
            </div>
          </div>
        </div>
      </div>

      <!-- Pass Rate by Campaign -->
      <div class="rounded-xl border border-border bg-secondary p-6">
        <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-6">{{ t('companyPanel.analytics.passRateByCampaign') }}</h2>
        <div class="space-y-4">
          <div v-for="item in passRateByCampaign" :key="item.name" class="space-y-1.5">
            <div class="flex items-center justify-between text-xs">
              <span class="font-semibold text-foreground truncate max-w-[60%]">{{ item.name }}</span>
              <span class="text-muted-foreground shrink-0">{{ item.rate }}%</span>
            </div>
            <div class="h-2 rounded-full bg-muted overflow-hidden">
              <div
                class="h-full rounded-full transition-all duration-500"
                :class="item.rate >= 70 ? 'bg-emerald-500' : item.rate >= 50 ? 'bg-amber-500' : 'bg-red-500'"
                :style="{ width: item.rate + '%' }"
              ></div>
            </div>
          </div>
        </div>
      </div>

    </div>

    <!-- Top Candidates -->
    <div class="rounded-xl border border-border bg-secondary p-6">
      <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-6">{{ t('companyPanel.analytics.topCandidates') }}</h2>
      <div class="overflow-x-auto">
        <table class="w-full text-sm">
          <thead>
            <tr class="border-b border-border">
              <th class="text-start py-2 pb-3 text-[11px] font-bold uppercase tracking-wider text-muted-foreground">#</th>
              <th class="text-start py-2 pb-3 text-[11px] font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.analytics.candidate') }}</th>
              <th class="text-start py-2 pb-3 text-[11px] font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.analytics.attempts') }}</th>
              <th class="text-start py-2 pb-3 text-[11px] font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.analytics.avgScore') }}</th>
              <th class="text-start py-2 pb-3 text-[11px] font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.analytics.passRate') }}</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-border">
            <tr v-for="(c, idx) in topCandidates" :key="c.id" class="hover:bg-muted/30 transition-colors">
              <td class="py-3 text-muted-foreground font-bold">{{ idx + 1 }}</td>
              <td class="py-3">
                <div class="flex items-center gap-2.5">
                  <div class="w-7 h-7 rounded-full bg-muted border border-border flex items-center justify-center shrink-0">
                    <span class="text-[10px] font-black text-foreground">{{ c.initials }}</span>
                  </div>
                  <div>
                    <p class="font-semibold text-foreground">{{ c.name }}</p>
                    <p class="text-xs text-muted-foreground">{{ c.email }}</p>
                  </div>
                </div>
              </td>
              <td class="py-3 text-foreground font-semibold">{{ c.attempts }}</td>
              <td class="py-3">
                <span class="font-black text-foreground">{{ c.avgScore }}%</span>
              </td>
              <td class="py-3">
                <span
                  class="text-[10px] font-bold uppercase tracking-wide px-2 py-0.5 rounded-md"
                  :class="c.passRate >= 70 ? 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400' : 'bg-amber-100 text-amber-700 dark:bg-amber-900/40 dark:text-amber-400'"
                >
                  {{ c.passRate }}%
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useLocale } from '@/composables/useLocale'
import { ClipboardList, BarChart3, TrendingUp, Users } from 'lucide-vue-next'

const { t } = useLocale()

const kpis = computed(() => [
  { label: t('companyPanel.analytics.kpis.totalAttempts'),    value: '142', trend: '+18 this month', trendUp: true,  icon: ClipboardList },
  { label: t('companyPanel.analytics.kpis.avgPassRate'),      value: '78%', trend: '+4% vs last mo', trendUp: true,  icon: TrendingUp },
  { label: t('companyPanel.analytics.kpis.avgScore'),         value: '73%', trend: '−1% vs last mo', trendUp: false, icon: BarChart3 },
  { label: t('companyPanel.analytics.kpis.activeCampaigns'),  value: '4',   trend: '1 closing soon', trendUp: false, icon: Users },
])

const attemptsByStatus = [
  { label: 'Passed',      count: 89, pct: 63, color: 'bg-emerald-500' },
  { label: 'Failed',      count: 32, pct: 23, color: 'bg-red-500' },
  { label: 'In Progress', count: 15, pct: 10, color: 'bg-sky-500' },
  { label: 'Not Started', count: 6,  pct: 4,  color: 'bg-muted-foreground/50' },
]

const passRateByCampaign = [
  { name: 'Frontend Basics Q1',  rate: 83 },
  { name: 'Vue 3 Assessment',    rate: 75 },
  { name: 'Node.js Evaluation',  rate: 61 },
  { name: 'React Dev Test 2025', rate: 55 },
  { name: 'CSS Mastery Check',   rate: 90 },
]

const topCandidates = [
  { id: 1, name: 'Alice Martin',  email: 'alice@techcorp.com',  initials: 'AM', attempts: 5, avgScore: 91, passRate: 100 },
  { id: 2, name: 'Eva Moreau',    email: 'eva@techcorp.com',    initials: 'EM', attempts: 4, avgScore: 86, passRate: 100 },
  { id: 3, name: 'Hugo Bernard',  email: 'hugo@techcorp.com',   initials: 'HB', attempts: 3, avgScore: 79, passRate: 67  },
  { id: 4, name: 'Bob Dupont',    email: 'bob@techcorp.com',    initials: 'BD', attempts: 6, avgScore: 74, passRate: 83  },
  { id: 5, name: 'Clara Reyes',   email: 'clara@techcorp.com',  initials: 'CR', attempts: 2, avgScore: 68, passRate: 50  },
]
</script>
