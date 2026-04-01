<template>
  <div class="space-y-6">

    <!-- Header -->
    <div>
      <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-1">
        {{ t('certificates.subtitle') }}
      </p>
      <h1 class="text-3xl font-black tracking-tight text-foreground">{{ t('certificates.title') }}</h1>
    </div>

    <!-- Error -->
    <div
      v-if="loadError"
      class="flex items-center gap-3 px-4 py-3 rounded-xl bg-red-50 dark:bg-red-950/30 border border-red-200 dark:border-red-900 text-sm text-red-700 dark:text-red-400"
    >
      <CircleAlert class="w-4 h-4 shrink-0" /> {{ loadError }}
      <button class="ms-auto text-xs font-bold underline" @click="load">{{ t('common.retry') }}</button>
    </div>

    <!-- Loading -->
    <div v-if="loading" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
      <div v-for="i in 3" :key="i" class="rounded-2xl border border-border bg-secondary p-6 space-y-4">
        <div class="flex items-center gap-3">
          <div class="w-12 h-12 rounded-2xl bg-muted animate-pulse shrink-0" />
          <div class="flex-1 space-y-2">
            <div class="h-4 rounded bg-muted animate-pulse w-3/4" />
            <div class="h-3 rounded bg-muted animate-pulse w-1/2" />
          </div>
        </div>
        <div class="h-8 rounded-lg bg-muted animate-pulse" />
      </div>
    </div>

    <!-- Empty -->
    <EmptyData
      v-else-if="certificates.length === 0 && !loadError"
      :icon="Award"
      :title="t('certificates.emptyTitle')"
      :description="t('certificates.emptyDesc')"
    >
      <button
        class="flex items-center gap-2 px-4 py-2.5 rounded-lg bg-foreground text-background text-sm font-semibold hover:bg-foreground/85 transition-colors mt-2"
        @click="router.push({ name: 'CandidatTests' })"
      >
        <ClipboardList class="w-4 h-4" /> {{ t('candidatTests.title') }}
      </button>
    </EmptyData>

    <!-- Certificate cards -->
    <div v-else class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
      <div
        v-for="cert in certificates"
        :key="cert.id"
        class="relative rounded-2xl border border-amber-200 dark:border-amber-800/60 bg-gradient-to-br from-amber-50/60 to-yellow-50/30 dark:from-amber-950/20 dark:to-yellow-950/10 p-6 flex flex-col gap-4 overflow-hidden"
      >
        <!-- Decorative star -->
        <div class="absolute -top-4 -end-4 w-20 h-20 rounded-full bg-amber-100/40 dark:bg-amber-900/20" />

        <!-- Header -->
        <div class="flex items-start gap-3">
          <div class="w-12 h-12 rounded-2xl bg-amber-100 dark:bg-amber-900/40 flex items-center justify-center shrink-0">
            <Award class="w-6 h-6 text-amber-600 dark:text-amber-400" />
          </div>
          <div class="min-w-0 flex-1">
            <h3 class="font-bold text-foreground truncate">{{ cert.campaignName }}</h3>
            <p class="text-xs text-muted-foreground mt-0.5">
              {{ t('certificates.issuedOn') }} {{ formatDate(cert.issuedAt) }}
            </p>
          </div>
        </div>

        <!-- Score -->
        <div class="flex items-center gap-3">
          <span class="text-3xl font-black text-amber-600 dark:text-amber-400">{{ Math.round(cert.percentage) }}%</span>
          <span class="text-xs font-bold uppercase tracking-wide text-amber-700 dark:text-amber-300 bg-amber-100 dark:bg-amber-900/40 px-2 py-0.5 rounded-full">
            {{ t('certificates.passed') }}
          </span>
        </div>

        <!-- Certificate code -->
        <div class="bg-white/60 dark:bg-black/20 rounded-lg px-3 py-2 flex items-center justify-between gap-2">
          <span class="text-[10px] font-mono text-muted-foreground truncate">{{ cert.certificateCode }}</span>
          <button
            class="shrink-0 text-xs font-bold text-amber-700 dark:text-amber-400 hover:underline"
            @click="copyCode(cert.certificateCode)"
          >
            {{ copied === cert.certificateCode ? '✓' : t('certificates.copy') }}
          </button>
        </div>

        <!-- Verify link -->
        <a
          :href="`/verify/${cert.certificateCode}`"
          target="_blank"
          rel="noopener"
          class="flex items-center justify-center gap-2 px-4 py-2 rounded-lg border border-amber-300 dark:border-amber-700 text-sm font-semibold text-amber-700 dark:text-amber-400 hover:bg-amber-50 dark:hover:bg-amber-950/30 transition-colors"
        >
          <ExternalLink class="w-3.5 h-3.5" /> {{ t('certificates.verify') }}
        </a>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import EmptyData from '@/components/common/EmptyData.vue'
import { useLocale } from '@/composables/useLocale'
import { getMyCertificatesApi } from '@/utils/api'
import type { CertificateItem } from '@/utils/models'
import { Award, ClipboardList, CircleAlert, ExternalLink } from 'lucide-vue-next'

const { t }  = useLocale()
const router = useRouter()

const loading      = ref(true)
const loadError    = ref<string | null>(null)
const certificates = ref<CertificateItem[]>([])
const copied       = ref<string | null>(null)

async function load() {
  loading.value   = true
  loadError.value = null
  const { data, error } = await getMyCertificatesApi()
  if (error || !data) {
    loadError.value = error ?? 'Failed to load certificates'
  } else {
    certificates.value = data
  }
  loading.value = false
}

async function copyCode(code: string) {
  try {
    await navigator.clipboard.writeText(code)
    copied.value = code
    setTimeout(() => { copied.value = null }, 2000)
  } catch { /* ignore */ }
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' })
}

onMounted(load)
</script>
