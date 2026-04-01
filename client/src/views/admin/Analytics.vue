<template>
  <div class="space-y-8">

    <!-- Header -->
    <div>
      <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-1.5">{{ t('analytics.insights') }}</p>
      <h1 class="text-3xl font-black tracking-tight text-foreground">{{ t('analytics.title') }}</h1>
    </div>

    <!-- KPI stripe — always visible -->
    <div class="grid grid-cols-2 lg:grid-cols-4 border-y border-border divide-y lg:divide-y-0 lg:divide-x divide-border">
      <div v-for="kpi in kpis" :key="kpi.label" class="px-6 py-7">
        <div class="flex items-center gap-2 mb-3">
          <component :is="kpi.icon" class="w-3.5 h-3.5 text-muted-foreground" />
          <span class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ kpi.label }}</span>
        </div>
        <div class="text-4xl font-black text-foreground tracking-tight">{{ kpi.value }}</div>
        <div class="flex items-center gap-1.5 mt-2">
          <TrendingUp v-if="kpi.up" class="w-3 h-3 text-emerald-600" />
          <TrendingDown v-else class="w-3 h-3 text-amber-600" />
          <span class="text-xs font-medium" :class="kpi.up ? 'text-emerald-600' : 'text-amber-600'">{{ kpi.change }}</span>
        </div>
      </div>
    </div>

    <!-- Tabs -->
    <div>
      <!-- Tab bar -->
      <div class="flex items-center gap-0 border-b border-border">
        <button
          v-for="tab in tabs"
          :key="tab.id"
          @click="activeTab = tab.id"
          class="relative flex items-center gap-2 px-4 py-2.5 text-sm font-medium transition-colors outline-none"
          :class="activeTab === tab.id
            ? 'text-foreground'
            : 'text-muted-foreground hover:text-foreground'"
        >
          <component :is="tab.icon" class="w-3.5 h-3.5" />
          {{ tab.label }}
          <span
            v-if="activeTab === tab.id"
            class="absolute bottom-0 left-0 right-0 h-0.5 bg-foreground rounded-t-full"
          />
        </button>
      </div>

      <!-- Tab content -->
      <div class="pt-8">

        <!-- ── Overview ── -->
        <div v-if="activeTab === 'overview'" class="space-y-10">
          <div class="grid grid-cols-1 lg:grid-cols-2 gap-12">
            <!-- Attempts by status -->
            <div>
              <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.overviewTab.attemptsByStatus') }}</h2>
              <div class="space-y-4">
                <div v-for="item in attemptStats" :key="item.label">
                  <div class="flex items-center justify-between text-sm mb-1.5">
                    <div class="flex items-center gap-2">
                      <span class="w-2 h-2 rounded-full shrink-0" :class="item.dot"></span>
                      <span class="font-medium text-foreground">{{ item.label }}</span>
                    </div>
                    <span class="font-bold text-foreground tabular-nums">{{ item.count.toLocaleString() }}</span>
                  </div>
                  <div class="w-full h-1.5 bg-muted rounded-full overflow-hidden">
                    <div class="h-full rounded-full transition-all duration-700" :class="item.bar" :style="{ width: item.pct + '%' }"></div>
                  </div>
                  <p class="text-xs text-muted-foreground mt-1">{{ item.pct }}{{ t('analytics.overviewTab.ofTotal') }}</p>
                </div>
              </div>
            </div>

            <!-- Pass rate by company -->
            <div>
              <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.overviewTab.passRateByCompany') }}</h2>
              <div class="space-y-4">
                <div v-for="c in passRates" :key="c.name">
                  <div class="flex items-center justify-between text-sm mb-1.5">
                    <span class="font-medium text-foreground">{{ c.name }}</span>
                    <span class="font-black tabular-nums" :class="c.rate >= 70 ? 'text-emerald-600' : c.rate >= 50 ? 'text-amber-600' : 'text-red-500'">{{ c.rate }}%</span>
                  </div>
                  <div class="w-full h-1.5 bg-muted rounded-full overflow-hidden">
                    <div class="h-full rounded-full transition-all duration-700" :class="c.rate >= 70 ? 'bg-emerald-500' : c.rate >= 50 ? 'bg-amber-400' : 'bg-red-400'" :style="{ width: c.rate + '%' }"></div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Role distribution -->
          <div>
            <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.overviewTab.userDistributionByRole') }}</h2>
            <div class="grid grid-cols-2 sm:grid-cols-4 border border-border rounded-xl overflow-hidden divide-y sm:divide-y-0 sm:divide-x divide-border">
              <div
                v-for="role in roleDistribution"
                :key="role.key"
                class="flex flex-col items-center gap-3 py-8 px-4 bg-background hover:bg-muted/20 transition-colors"
              >
                <div :class="role.iconBg" class="w-11 h-11 rounded-xl flex items-center justify-center">
                  <component :is="role.icon" :class="role.iconColor" class="w-5 h-5" />
                </div>
                <div class="text-3xl font-black text-foreground">{{ role.count }}</div>
                <span :class="role.chip" class="text-[10px] font-bold uppercase tracking-wide px-2 py-0.5 rounded-md">
                  {{ t(`users.roles.${role.key}`) }}
                </span>
              </div>
            </div>
          </div>
        </div>

        <!-- ── Users ── -->
        <div v-else-if="activeTab === 'users'" class="space-y-10">

          <!-- Top row: registration trend + active/inactive -->
          <div class="grid grid-cols-1 lg:grid-cols-2 gap-12">

            <!-- New users by month -->
            <div>
              <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.usersTab.newRegistrations') }}</h2>
              <div class="space-y-3">
                <div v-for="m in userGrowth" :key="m.month">
                  <div class="flex items-center justify-between text-sm mb-1">
                    <span class="font-medium text-foreground w-10 shrink-0">{{ m.month }}</span>
                    <span class="font-bold tabular-nums text-foreground">{{ m.count }}</span>
                  </div>
                  <div class="w-full h-2 bg-muted rounded-full overflow-hidden">
                    <div
                      class="h-full bg-foreground rounded-full transition-all duration-700"
                      :style="{ width: (m.count / userGrowthMax * 100) + '%' }"
                    ></div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Active vs Inactive -->
            <div>
              <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.usersTab.activeVsInactive') }}</h2>
              <div class="border border-border rounded-xl divide-y divide-border overflow-hidden">
                <div v-for="seg in userSegments" :key="seg.label" class="flex items-center gap-4 px-5 py-4 hover:bg-muted/20 transition-colors">
                  <div class="w-10 h-10 rounded-xl flex items-center justify-center shrink-0" :class="seg.iconBg">
                    <component :is="seg.icon" class="w-4.5 h-4.5" :class="seg.iconColor" />
                  </div>
                  <div class="flex-1 min-w-0">
                    <div class="flex items-center justify-between mb-1">
                      <span class="text-sm font-semibold text-foreground">{{ seg.label }}</span>
                      <span class="text-sm font-black tabular-nums text-foreground">{{ seg.count }}</span>
                    </div>
                    <div class="w-full h-1.5 bg-muted rounded-full overflow-hidden">
                      <div class="h-full rounded-full transition-all duration-700" :class="seg.bar" :style="{ width: seg.pct + '%' }"></div>
                    </div>
                  </div>
                  <span class="text-xs font-bold tabular-nums shrink-0" :class="seg.pctColor">{{ seg.pct }}%</span>
                </div>
              </div>
            </div>
          </div>

          <!-- Role distribution table -->
          <div>
            <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.usersTab.usersByRole') }}</h2>
            <div class="border border-border rounded-xl overflow-hidden">
              <table class="w-full text-sm">
                <thead>
                  <tr class="border-b border-border bg-muted/30">
                    <th class="text-left px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.usersTab.role') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.usersTab.count') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden sm:table-cell">{{ t('analytics.usersTab.share') }}</th>
                    <th class="px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden md:table-cell">{{ t('analytics.usersTab.distribution') }}</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-border">
                  <tr v-for="role in roleDistribution" :key="role.key" class="hover:bg-muted/20 transition-colors">
                    <td class="px-5 py-3.5">
                      <div class="flex items-center gap-2.5">
                        <div class="w-7 h-7 rounded-lg flex items-center justify-center shrink-0" :class="role.iconBg">
                          <component :is="role.icon" class="w-3.5 h-3.5" :class="role.iconColor" />
                        </div>
                        <span class="font-semibold text-foreground">{{ t(`users.roles.${role.key}`) }}</span>
                      </div>
                    </td>
                    <td class="px-5 py-3.5 text-right font-bold tabular-nums text-foreground">{{ role.count }}</td>
                    <td class="px-5 py-3.5 text-right font-medium tabular-nums text-muted-foreground hidden sm:table-cell">
                      {{ Math.round(role.count / totalUsers * 100) }}%
                    </td>
                    <td class="px-5 py-3.5 hidden md:table-cell">
                      <div class="w-full h-1.5 bg-muted rounded-full overflow-hidden">
                        <div class="h-full rounded-full transition-all duration-700" :class="role.iconColor.replace('text-', 'bg-')" :style="{ width: (role.count / totalUsers * 100) + '%' }"></div>
                      </div>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Top performers -->
          <div>
            <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.usersTab.topCandidates') }}</h2>
            <div class="border border-border rounded-xl overflow-hidden">
              <table class="w-full text-sm">
                <thead>
                  <tr class="border-b border-border bg-muted/30">
                    <th class="text-left px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">#</th>
                    <th class="text-left px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.usersTab.candidate') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.usersTab.avgScore') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden sm:table-cell">{{ t('analytics.usersTab.attempts') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden md:table-cell">{{ t('analytics.usersTab.passRate') }}</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-border">
                  <tr v-for="(p, i) in topCandidates" :key="p.name" class="hover:bg-muted/20 transition-colors">
                    <td class="px-5 py-3.5 text-sm font-bold tabular-nums text-muted-foreground">{{ i + 1 }}</td>
                    <td class="px-5 py-3.5">
                      <div class="flex items-center gap-2.5">
                        <div class="w-7 h-7 rounded-full bg-foreground text-background flex items-center justify-center text-[10px] font-black shrink-0">
                          {{ p.initials }}
                        </div>
                        <div>
                          <p class="font-semibold text-foreground">{{ p.name }}</p>
                          <p class="text-xs text-muted-foreground">{{ p.company }}</p>
                        </div>
                      </div>
                    </td>
                    <td class="px-5 py-3.5 text-right font-black tabular-nums" :class="p.score >= 80 ? 'text-emerald-600' : p.score >= 60 ? 'text-amber-600' : 'text-red-500'">{{ p.score }}%</td>
                    <td class="px-5 py-3.5 text-right font-medium tabular-nums text-muted-foreground hidden sm:table-cell">{{ p.attempts }}</td>
                    <td class="px-5 py-3.5 text-right font-medium tabular-nums text-muted-foreground hidden md:table-cell">{{ p.passRate }}%</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>

        <!-- ── Companies ── -->
        <div v-else-if="activeTab === 'companies'" class="space-y-10">

          <!-- Company leaderboard -->
          <div>
            <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.companiesTab.companyPerformance') }}</h2>
            <div class="border border-border rounded-xl overflow-hidden">
              <table class="w-full text-sm">
                <thead>
                  <tr class="border-b border-border bg-muted/30">
                    <th class="text-left px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.companiesTab.company') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.companiesTab.members') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.companiesTab.campaigns') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden sm:table-cell">{{ t('analytics.companiesTab.attempts') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.companiesTab.passRate') }}</th>
                    <th class="px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden md:table-cell">{{ t('analytics.companiesTab.trend') }}</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-border">
                  <tr v-for="c in companyPerformance" :key="c.name" class="hover:bg-muted/20 transition-colors">
                    <td class="px-5 py-3.5">
                      <div class="flex items-center gap-2.5">
                        <div class="w-8 h-8 rounded-lg bg-muted flex items-center justify-center text-xs font-black text-foreground shrink-0">
                          {{ c.name.slice(0, 2).toUpperCase() }}
                        </div>
                        <div>
                          <p class="font-semibold text-foreground">{{ c.name }}</p>
                          <p class="text-xs text-muted-foreground">{{ c.industry }}</p>
                        </div>
                      </div>
                    </td>
                    <td class="px-5 py-3.5 text-right font-bold tabular-nums text-foreground">{{ c.members }}</td>
                    <td class="px-5 py-3.5 text-right font-medium tabular-nums text-muted-foreground">{{ c.campaigns }}</td>
                    <td class="px-5 py-3.5 text-right font-medium tabular-nums text-muted-foreground hidden sm:table-cell">{{ c.attempts }}</td>
                    <td class="px-5 py-3.5 text-right">
                      <span class="font-black tabular-nums" :class="c.passRate >= 70 ? 'text-emerald-600' : c.passRate >= 50 ? 'text-amber-600' : 'text-red-500'">{{ c.passRate }}%</span>
                    </td>
                    <td class="px-5 py-3.5 hidden md:table-cell">
                      <div class="flex items-center gap-1" :class="c.up ? 'text-emerald-600' : 'text-amber-600'">
                        <TrendingUp v-if="c.up" class="w-3.5 h-3.5" />
                        <TrendingDown v-else class="w-3.5 h-3.5" />
                        <span class="text-xs font-semibold">{{ c.trend }}</span>
                      </div>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Two-col: member growth + industry split -->
          <div class="grid grid-cols-1 lg:grid-cols-2 gap-12">

            <!-- Member count per company -->
            <div>
              <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.companiesTab.membersPerCompany') }}</h2>
              <div class="space-y-3">
                <div v-for="c in companyPerformance" :key="c.name + '-bar'">
                  <div class="flex items-center justify-between text-sm mb-1">
                    <span class="font-medium text-foreground truncate">{{ c.name }}</span>
                    <span class="font-bold tabular-nums text-foreground ml-2 shrink-0">{{ c.members }}</span>
                  </div>
                  <div class="w-full h-2 bg-muted rounded-full overflow-hidden">
                    <div
                      class="h-full bg-foreground rounded-full transition-all duration-700"
                      :style="{ width: (c.members / maxMembers * 100) + '%' }"
                    ></div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Pass rate bars -->
            <div>
              <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.companiesTab.passRateBreakdown') }}</h2>
              <div class="space-y-3">
                <div v-for="c in companyPerformance" :key="c.name + '-rate'">
                  <div class="flex items-center justify-between text-sm mb-1">
                    <span class="font-medium text-foreground truncate">{{ c.name }}</span>
                    <span class="font-black tabular-nums ml-2 shrink-0" :class="c.passRate >= 70 ? 'text-emerald-600' : c.passRate >= 50 ? 'text-amber-600' : 'text-red-500'">{{ c.passRate }}%</span>
                  </div>
                  <div class="w-full h-2 bg-muted rounded-full overflow-hidden">
                    <div
                      class="h-full rounded-full transition-all duration-700"
                      :class="c.passRate >= 70 ? 'bg-emerald-500' : c.passRate >= 50 ? 'bg-amber-400' : 'bg-red-400'"
                      :style="{ width: c.passRate + '%' }"
                    ></div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ── Campaigns ── -->
        <div v-else-if="activeTab === 'campaigns'" class="space-y-10">

          <!-- Campaign KPIs -->
          <div class="grid grid-cols-2 sm:grid-cols-4 border border-border rounded-xl overflow-hidden divide-y sm:divide-y-0 sm:divide-x divide-border">
            <div v-for="stat in campaignKpis" :key="stat.label" class="flex flex-col gap-1.5 px-6 py-6 hover:bg-muted/20 transition-colors">
              <div class="flex items-center gap-2">
                <component :is="stat.icon" class="w-3.5 h-3.5 text-muted-foreground" />
                <span class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ stat.label }}</span>
              </div>
              <div class="text-3xl font-black text-foreground tracking-tight">{{ stat.value }}</div>
              <span class="text-xs font-medium text-muted-foreground">{{ stat.sub }}</span>
            </div>
          </div>

          <!-- Campaign list -->
          <div>
            <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.campaignsTab.recentCampaigns') }}</h2>
            <div class="border border-border rounded-xl overflow-hidden">
              <table class="w-full text-sm">
                <thead>
                  <tr class="border-b border-border bg-muted/30">
                    <th class="text-left px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.campaignsTab.campaign') }}</th>
                    <th class="text-left px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden sm:table-cell">{{ t('analytics.campaignsTab.company') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.campaignsTab.invited') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground hidden md:table-cell">{{ t('analytics.campaignsTab.completed') }}</th>
                    <th class="text-right px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.campaignsTab.passRate') }}</th>
                    <th class="text-center px-5 py-3 text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ t('analytics.campaignsTab.status') }}</th>
                  </tr>
                </thead>
                <tbody class="divide-y divide-border">
                  <tr v-for="c in recentCampaigns" :key="c.name" class="hover:bg-muted/20 transition-colors">
                    <td class="px-5 py-3.5">
                      <p class="font-semibold text-foreground">{{ c.name }}</p>
                      <p class="text-xs text-muted-foreground">{{ c.questionnaire }}</p>
                    </td>
                    <td class="px-5 py-3.5 text-sm text-muted-foreground hidden sm:table-cell">{{ c.company }}</td>
                    <td class="px-5 py-3.5 text-right font-bold tabular-nums text-foreground">{{ c.invited }}</td>
                    <td class="px-5 py-3.5 text-right font-medium tabular-nums text-muted-foreground hidden md:table-cell">{{ c.completed }}</td>
                    <td class="px-5 py-3.5 text-right">
                      <span class="font-black tabular-nums" :class="c.passRate >= 70 ? 'text-emerald-600' : c.passRate >= 50 ? 'text-amber-600' : 'text-red-500'">{{ c.passRate }}%</span>
                    </td>
                    <td class="px-5 py-3.5 text-center">
                      <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-md text-[11px] font-bold uppercase tracking-wide" :class="c.statusClass">
                        <span class="w-1.5 h-1.5 rounded-full" :class="c.dotClass"></span>
                        {{ c.status }}
                      </span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

          <!-- Completion funnel -->
          <div>
            <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground mb-5">{{ t('analytics.campaignsTab.attemptFunnel') }}</h2>
            <div class="space-y-4">
              <div v-for="step in attemptFunnel" :key="step.label">
                <div class="flex items-center justify-between text-sm mb-1.5">
                  <div class="flex items-center gap-2">
                    <span class="w-2 h-2 rounded-full shrink-0" :class="step.dot"></span>
                    <span class="font-medium text-foreground">{{ step.label }}</span>
                  </div>
                  <span class="font-bold text-foreground tabular-nums">{{ step.count.toLocaleString() }}</span>
                </div>
                <div class="w-full h-2 bg-muted rounded-full overflow-hidden">
                  <div class="h-full rounded-full transition-all duration-700" :class="step.bar" :style="{ width: step.pct + '%' }"></div>
                </div>
                <p class="text-xs text-muted-foreground mt-1">{{ step.pct }}{{ t('analytics.campaignsTab.ofInvited') }}</p>
              </div>
            </div>
          </div>
        </div>

      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useLocale } from '@/composables/useLocale'
import {
  LayoutDashboard, Users, Building2, Megaphone,
  TrendingUp, TrendingDown, ClipboardList, BookOpen,
  ShieldCheck, UserCog, GraduationCap, User,
  Activity, CheckCircle2, Clock3, XCircle,
} from 'lucide-vue-next'
import { UserRole, getRoleAvatarStyles, getRoleChipStyles } from '@/utils/roles'

const activeTab = ref('overview')

const { t } = useLocale()

const tabs = computed(() => [
  { id: 'overview',   label: t('analytics.tabs.overview'),   icon: LayoutDashboard },
  { id: 'users',      label: t('analytics.tabs.users'),      icon: Users },
  { id: 'companies',  label: t('analytics.tabs.companies'),  icon: Building2 },
  { id: 'campaigns',  label: t('analytics.tabs.campaigns'),  icon: Megaphone },
])

// ── Global KPIs ──────────────────────────────────────────────────────────────
const kpis = computed(() => [
  { label: t('analytics.kpis.totalAttempts'),   value: '1,842', change: '+12% this month',    up: true,  icon: ClipboardList },
  { label: t('analytics.kpis.avgPassRate'),   value: '67%',   change: '+4% vs last month',  up: true,  icon: BookOpen },
  { label: t('analytics.kpis.avgScore'),       value: '71.3',  change: '-1.2 pts vs last',   up: false, icon: TrendingUp },
  { label: t('analytics.kpis.activeCampaigns'), value: '14',    change: '+2 this week',       up: true,  icon: Building2 },
])

// ── Overview ─────────────────────────────────────────────────────────────────
const attemptStats = [
  { label: 'Submitted',   count: 1204, pct: 65, dot: 'bg-emerald-500', bar: 'bg-emerald-500' },
  { label: 'In Progress', count: 387,  pct: 21, dot: 'bg-sky-500',     bar: 'bg-sky-500' },
  { label: 'Timed Out',   count: 183,  pct: 10, dot: 'bg-amber-400',   bar: 'bg-amber-400' },
  { label: 'Abandoned',   count: 68,   pct: 4,  dot: 'bg-red-400',     bar: 'bg-red-400' },
]

const passRates = [
  { name: 'EduWorld',   rate: 82 },
  { name: 'TechCorp',   rate: 78 },
  { name: 'FinanceHub', rate: 65 },
  { name: 'RetailZone', rate: 61 },
  { name: 'HealthPlus', rate: 54 },
]

const roleDistribution = computed(() => [
  { key: 'admin',        value: UserRole.Admin,        count: 2,   icon: ShieldCheck,   iconColor: 'text-red-600',     iconBg: getRoleAvatarStyles(UserRole.Admin),        chip: getRoleChipStyles(UserRole.Admin)        },
  { key: 'companyAdmin', value: UserRole.CompanyAdmin, count: 24,  icon: UserCog,       iconColor: 'text-sky-600',     iconBg: getRoleAvatarStyles(UserRole.CompanyAdmin), chip: getRoleChipStyles(UserRole.CompanyAdmin) },
  { key: 'formateur',    value: UserRole.Formateur,    count: 58,  icon: GraduationCap, iconColor: 'text-violet-600',  iconBg: getRoleAvatarStyles(UserRole.Formateur),    chip: getRoleChipStyles(UserRole.Formateur)    },
  { key: 'condidat',     value: UserRole.Condidat,     count: 228, icon: User,          iconColor: 'text-emerald-600', iconBg: getRoleAvatarStyles(UserRole.Condidat),     chip: getRoleChipStyles(UserRole.Condidat)     },
])

// ── Users tab ─────────────────────────────────────────────────────────────────
const userGrowth = [
  { month: 'Oct', count: 28 },
  { month: 'Nov', count: 35 },
  { month: 'Dec', count: 22 },
  { month: 'Jan', count: 41 },
  { month: 'Feb', count: 53 },
  { month: 'Mar', count: 47 },
]
const userGrowthMax = computed(() => Math.max(...userGrowth.map(m => m.count)))

const userSegments = [
  { label: 'Active (last 30 days)',  count: 198, pct: 63, icon: Activity,      iconColor: 'text-emerald-600', iconBg: 'bg-emerald-100 dark:bg-emerald-900/30', bar: 'bg-emerald-500', pctColor: 'text-emerald-600' },
  { label: 'Inactive (30–90 days)', count: 74,  pct: 24, icon: Clock3,        iconColor: 'text-amber-600',   iconBg: 'bg-amber-100 dark:bg-amber-900/30',    bar: 'bg-amber-400',   pctColor: 'text-amber-600' },
  { label: 'Dormant (90+ days)',    count: 40,  pct: 13, icon: XCircle,       iconColor: 'text-red-500',     iconBg: 'bg-red-100 dark:bg-red-900/30',        bar: 'bg-red-400',     pctColor: 'text-red-500' },
]

const totalUsers = computed(() => roleDistribution.value.reduce((s, r) => s + r.count, 0))

const topCandidates = [
  { name: 'Alice Dupont',    initials: 'AD', company: 'EduWorld',   score: 94, attempts: 6,  passRate: 100 },
  { name: 'Karim Bensalem',  initials: 'KB', company: 'TechCorp',   score: 91, attempts: 4,  passRate: 100 },
  { name: 'Marie Leclerc',   initials: 'ML', company: 'HealthPlus', score: 88, attempts: 5,  passRate: 80  },
  { name: 'Omar El Fassi',   initials: 'OE', company: 'FinanceHub', score: 85, attempts: 8,  passRate: 75  },
  { name: 'Sara Fontaine',   initials: 'SF', company: 'EduWorld',   score: 83, attempts: 3,  passRate: 100 },
]

// ── Companies tab ─────────────────────────────────────────────────────────────
const companyPerformance = [
  { name: 'EduWorld',   industry: 'Education',   members: 68, campaigns: 12, attempts: 421, passRate: 82, up: true,  trend: '+5%' },
  { name: 'TechCorp',   industry: 'Technology',  members: 54, campaigns: 9,  attempts: 318, passRate: 78, up: true,  trend: '+2%' },
  { name: 'FinanceHub', industry: 'Finance',      members: 47, campaigns: 7,  attempts: 276, passRate: 65, up: false, trend: '-3%' },
  { name: 'RetailZone', industry: 'Retail',       members: 39, campaigns: 5,  attempts: 193, passRate: 61, up: false, trend: '-1%' },
  { name: 'HealthPlus', industry: 'Healthcare',   members: 32, campaigns: 4,  attempts: 157, passRate: 54, up: true,  trend: '+4%' },
]
const maxMembers = computed(() => Math.max(...companyPerformance.map(c => c.members)))

// ── Campaigns tab ─────────────────────────────────────────────────────────────
const campaignKpis = [
  { label: 'Total',     value: '38',   sub: 'All time',      icon: Megaphone },
  { label: 'Active',    value: '14',   sub: 'Running now',   icon: Activity },
  { label: 'Completed', value: '21',   sub: 'Fully done',    icon: CheckCircle2 },
  { label: 'Avg. Size', value: '28',   sub: 'Candidates',    icon: Users },
]

const recentCampaigns = [
  { name: 'Spring Hiring 2026', questionnaire: 'JS Fundamentals', company: 'TechCorp',   invited: 40, completed: 33, passRate: 79, status: 'Active',    statusClass: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/30 dark:text-emerald-400', dotClass: 'bg-emerald-500' },
  { name: 'Q1 Assessment',      questionnaire: 'Finance Basics',  company: 'FinanceHub', invited: 28, completed: 28, passRate: 68, status: 'Closed',    statusClass: 'bg-muted text-muted-foreground',                                                 dotClass: 'bg-border' },
  { name: 'Retail Onboarding',  questionnaire: 'Product Knowledge',company: 'RetailZone', invited: 22, completed: 19, passRate: 61, status: 'Active',    statusClass: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/30 dark:text-emerald-400', dotClass: 'bg-emerald-500' },
  { name: 'Health Cert. 2026',  questionnaire: 'Medical Ethics',  company: 'HealthPlus', invited: 35, completed: 12, passRate: 58, status: 'Active',    statusClass: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/30 dark:text-emerald-400', dotClass: 'bg-emerald-500' },
  { name: 'EduWorld Feb Batch', questionnaire: 'Pedagogy 101',    company: 'EduWorld',   invited: 50, completed: 50, passRate: 84, status: 'Closed',    statusClass: 'bg-muted text-muted-foreground',                                                 dotClass: 'bg-border' },
  { name: 'Dev Bootcamp Eval',  questionnaire: 'Algorithms',      company: 'TechCorp',   invited: 18, completed: 0,  passRate: 0,  status: 'Scheduled', statusClass: 'bg-sky-100 text-sky-700 dark:bg-sky-900/30 dark:text-sky-400',                   dotClass: 'bg-sky-500' },
]

const attemptFunnel = [
  { label: 'Invited',     count: 1842, pct: 100, dot: 'bg-foreground',  bar: 'bg-foreground' },
  { label: 'Started',     count: 1654, pct: 90,  dot: 'bg-sky-500',     bar: 'bg-sky-500' },
  { label: 'Completed',   count: 1387, pct: 75,  dot: 'bg-violet-500',  bar: 'bg-violet-500' },
  { label: 'Passed',      count: 929,  pct: 50,  dot: 'bg-emerald-500', bar: 'bg-emerald-500' },
]
</script>
