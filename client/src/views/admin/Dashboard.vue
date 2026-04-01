<template>
  <div class="space-y-10">

    <!-- Header -->
    <div class="flex items-end justify-between">
      <div>
        <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-1.5">{{ t('dashboard.overview') }}</p>
        <h1 class="text-3xl font-black tracking-tight text-foreground">{{ t('dashboard.title') }}</h1>
      </div>
      <span class="text-sm text-muted-foreground pb-1">March 12, 2026</span>
    </div>

    <!-- Stats — flat stripe with dividers -->
    <div class="grid grid-cols-2 lg:grid-cols-4 border-y border-border divide-y lg:divide-y-0 lg:divide-x divide-border">
      <div v-for="stat in stats" :key="stat.label" class="px-6 py-7">
        <div class="flex items-center gap-2 mb-3">
          <component :is="stat.icon" class="w-3.5 h-3.5 text-muted-foreground" />
          <span class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground">{{ stat.label }}</span>
        </div>
        <div class="text-4xl font-black text-foreground tracking-tight">{{ stat.value }}</div>
        <p class="text-xs mt-2 font-medium" :class="stat.trendUp ? 'text-emerald-600' : 'text-amber-600'">
          {{ stat.trend }}
        </p>
      </div>
    </div>

    <!-- Two columns -->
    <div class="grid grid-cols-1 lg:grid-cols-2 gap-12">

      <!-- Recent Companies -->
      <div>
        <div class="flex items-center justify-between mb-5">
          <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground">{{ t('dashboard.recentCompanies') }}</h2>
          <router-link
            to="/admin/companies"
            class="flex items-center gap-1 text-xs text-muted-foreground hover:text-foreground transition-colors font-medium"
          >
            {{ t('dashboard.viewAll') }} <ArrowRight class="w-3 h-3" />
          </router-link>
        </div>
        <div class="divide-y divide-border">
          <div
            v-for="c in recentCompanies"
            :key="c.id"
            class="flex items-center gap-3.5 py-3.5 hover:bg-muted/30 -mx-3 px-3 rounded-lg transition-colors"
          >
            <div class="w-8 h-8 rounded-lg border border-border bg-muted/60 flex items-center justify-center shrink-0">
              <span class="text-foreground font-black text-xs">{{ c.name.charAt(0) }}</span>
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-foreground truncate">{{ c.name }}</p>
              <p class="text-xs text-muted-foreground">{{ c.industry }}</p>
            </div>
            <div class="flex items-center gap-1.5 shrink-0">
              <span class="w-1.5 h-1.5 rounded-full" :class="c.active ? 'bg-emerald-500' : 'bg-amber-400'"></span>
              <span class="text-xs font-semibold" :class="c.active ? 'text-emerald-700 dark:text-emerald-400' : 'text-amber-700 dark:text-amber-400'">
                {{ c.active ? t('dashboard.active') : t('dashboard.pending') }}
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- Recent Users -->
      <div>
        <div class="flex items-center justify-between mb-5">
          <h2 class="text-[11px] font-bold uppercase tracking-widest text-foreground">{{ t('dashboard.recentUsers') }}</h2>
          <router-link
            to="/admin/users"
            class="flex items-center gap-1 text-xs text-muted-foreground hover:text-foreground transition-colors font-medium"
          >
            {{ t('dashboard.viewAll') }} <ArrowRight class="w-3 h-3" />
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
            v-for="u in recentUsers"
            :key="u.id"
            class="flex items-center gap-3.5 py-3.5 hover:bg-muted/30 -mx-3 px-3 rounded-lg transition-colors"
          >
            <div class="w-8 h-8 rounded-full bg-muted border border-border flex items-center justify-center shrink-0 overflow-hidden relative">
              <img v-if="u.imageUrl" :src="u.imageUrl" class="w-full h-full object-cover" />
              <span v-else class="text-foreground font-bold text-xs">{{ u.initials }}</span>
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-foreground truncate">{{ u.name }}</p>
              <p class="text-xs text-muted-foreground truncate">{{ u.email }}</p>
            </div>
            <span :class="getRoleChipStyles(u.role)" class="text-[10px] font-bold uppercase tracking-wide px-2 py-0.5 rounded-md shrink-0">
              {{ t(`users.roles.${u.role.charAt(0).toLowerCase() + u.role.slice(1)}`) }}
            </span>
          </div>
          <p v-if="!recentUsers.length && !userStore.list.isLoading" class="text-xs text-muted-foreground py-4 italic">{{ t('common.noData') }}</p>
        </div>
      </div>

    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue';
import { useLocale } from '@/composables/useLocale';
import { useUserStore } from '@/store/userStore';
import { Skeleton } from '@/components/ui/skeleton';
import { ArrowRight, Users, Building2, ClipboardList, BookOpen } from 'lucide-vue-next';
import { UserRole, getRoleChipStyles } from '@/utils/roles'

const { t } = useLocale();
const userStore = useUserStore();

onMounted(() => {
  userStore.list.fetchPage({ pageSize: 5, pageNumber: 1, orderBy: 'username' });
});

const stats = computed(() => [
  { label: t('dashboard.stats.companies'),        value: '24',  trend: '+3 this month',  trendUp: true,  icon: Building2 },
  { label: t('dashboard.stats.totalUsers'),      value: userStore.list.meta?.totalCount.toString() || '...', trend: '+18 this week',  trendUp: true,  icon: Users },
  { label: t('dashboard.stats.questionnaires'),   value: '87',  trend: '+5 published',   trendUp: true,  icon: BookOpen },
  { label: t('dashboard.stats.activeCampaigns'), value: '14',  trend: '3 closing soon', trendUp: false, icon: ClipboardList },
]);

const recentCompanies = [
  { id: 1, name: 'TechCorp',   industry: 'Technology', active: true },
  { id: 2, name: 'FinanceHub', industry: 'Finance',    active: true },
  { id: 3, name: 'HealthPlus', industry: 'Healthcare', active: false },
  { id: 4, name: 'EduWorld',   industry: 'Education',  active: true },
  { id: 5, name: 'RetailZone', industry: 'Retail',     active: false },
];

const recentUsers = computed(() => userStore.list.currentItems.slice(0, 5).map(u => ({
  id: u.id,
  name: u.userName,
  email: u.email,
  initials: u.userName.split(' ').filter(Boolean).map(n => n[0]).join('').toUpperCase().slice(0, 2),
  role: u.role as UserRole,
  imageUrl: u.imageUrl
})));
</script>
