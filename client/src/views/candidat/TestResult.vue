<template>
  <div class="space-y-8 max-w-2xl mx-auto">

    <!-- Loading skeleton -->
    <div v-if="loading" class="space-y-6">
      <div class="h-40 rounded-2xl bg-muted animate-pulse" />
      <div class="h-32 rounded-2xl bg-muted animate-pulse" />
    </div>

    <!-- Error -->
    <div
      v-else-if="loadError"
      class="flex flex-col items-center gap-3 py-16 text-center"
    >
      <CircleAlert class="w-10 h-10 text-red-500" />
      <p class="font-bold text-foreground">{{ loadError }}</p>
      <button
        class="px-4 py-2 rounded-lg border border-border text-sm font-semibold"
        @click="router.push({ name: 'CandidatTests' })"
      >{{ t('testResult.backToTests') }}</button>
    </div>

    <template v-else-if="result">

      <!-- Termination reason banner -->
      <div
        v-if="terminationReason"
        class="flex items-center gap-3 px-4 py-3 rounded-xl border"
        :class="{
          'bg-amber-50 border-amber-200 text-amber-800 dark:bg-amber-950/30 dark:border-amber-900 dark:text-amber-400': terminationReason === 'TabSwitchLimit',
          'bg-red-50 border-red-200 text-red-800 dark:bg-red-950/30 dark:border-red-900 dark:text-red-400': terminationReason === 'TimerExpired',
          'bg-muted border-border text-muted-foreground': terminationReason === 'UserQuit',
        }"
      >
        <component
          :is="terminationReason === 'TimerExpired' ? Clock : terminationReason === 'TabSwitchLimit' ? AlertTriangle : LogOut"
          class="w-4 h-4 shrink-0"
        />
        <p class="text-sm font-semibold">{{ t(`testResult.reason_${terminationReason}`) }}</p>
      </div>

      <!-- Hero banner -->
      <div
        :class="result.passed
          ? 'bg-emerald-50 dark:bg-emerald-950/30 border-emerald-200 dark:border-emerald-900'
          : 'bg-red-50 dark:bg-red-950/30 border-red-200 dark:border-red-900'"
        class="rounded-2xl border p-8 flex flex-col items-center text-center gap-4"
      >
        <div
          :class="result.passed
            ? 'bg-emerald-100 dark:bg-emerald-900/40 text-emerald-600 dark:text-emerald-400'
            : 'bg-red-100 dark:bg-red-900/40 text-red-600 dark:text-red-400'"
          class="w-20 h-20 rounded-full flex items-center justify-center"
        >
          <CheckCircle v-if="result.passed" class="w-10 h-10" />
          <XCircle v-else class="w-10 h-10" />
        </div>

        <div>
          <p v-if="result.questionnaireName" class="text-xs font-bold uppercase tracking-wider text-muted-foreground mb-1">
            {{ result.questionnaireName }}
          </p>
          <h1
            :class="result.passed ? 'text-emerald-700 dark:text-emerald-400' : 'text-red-700 dark:text-red-400'"
            class="text-3xl font-black"
          >
            {{ result.passed ? t('testResult.passedTitle') : t('testResult.failedTitle') }}
          </h1>
          <p class="text-muted-foreground mt-1 text-sm">
            {{ t('testResult.submittedOn') }} {{ formatDate(result.submittedAt) }}
          </p>
        </div>

        <!-- Score ring -->
        <div class="flex items-center gap-8 mt-2">
          <div class="text-center">
            <div
              :class="result.passed ? 'text-emerald-600 dark:text-emerald-400' : 'text-red-600 dark:text-red-400'"
              class="text-5xl font-black"
            >
              {{ Math.round(result.percentage) }}%
            </div>
            <div class="text-xs text-muted-foreground font-semibold uppercase tracking-wider mt-1">{{ t('testResult.percentage') }}</div>
          </div>
          <div class="h-12 w-px bg-border" />
          <div class="text-center">
            <div class="text-5xl font-black text-foreground">{{ Math.round(result.rawScore) }}</div>
            <div class="text-xs text-muted-foreground font-semibold uppercase tracking-wider mt-1">{{ t('testResult.score') }}</div>
          </div>
          <div class="h-12 w-px bg-border" />
          <div class="text-center">
            <div class="text-5xl font-black text-foreground">{{ Math.round(result.maxPossibleScore) }}</div>
            <div class="text-xs text-muted-foreground font-semibold uppercase tracking-wider mt-1">{{ t('testResult.maxScore') }}</div>
          </div>
        </div>

        <!-- Progress bar -->
        <div class="w-full max-w-xs">
          <div class="h-3 rounded-full bg-muted overflow-hidden">
            <div
              :class="result.passed ? 'bg-emerald-500' : 'bg-red-500'"
              class="h-full rounded-full transition-all duration-1000"
              :style="{ width: result.percentage + '%' }"
            />
          </div>
        </div>

        <!-- Attempt counter -->
        <p
          v-if="result.maxAttempts !== undefined && result.maxAttempts !== -1"
          :class="canRetry ? 'text-emerald-600 dark:text-emerald-400' : 'text-muted-foreground'"
          class="text-xs font-semibold"
        >
          <RefreshCcw class="w-3 h-3 inline shrink-0 mr-1" />
          {{ t('testResult.attemptInfo')
              .replace('{used}', String(attemptsUsed))
              .replace('{max}', String(result.maxAttempts)) }}
          <span v-if="result.remainingAttempts && result.remainingAttempts > 0" class="ml-2 font-bold">
            ({{ result.remainingAttempts }} {{ t('testResult.attemptsLeft') }})
          </span>
        </p>
        <p
          v-else-if="result.maxAttempts === -1"
          class="text-xs text-muted-foreground"
        >
          <RefreshCcw class="w-3 h-3 inline shrink-0 mr-1" />
          {{ t('testResult.unlimitedAttempts') }}
        </p>
      </div>

      <!-- AI Strengths shimmer / content -->
      <div class="space-y-4">

        <!-- Shimmer placeholders while generating -->
        <template v-if="generatingReport">
          <div class="rounded-xl border border-border overflow-hidden">
            <div class="px-5 pt-4 pb-2">
              <div class="h-3 w-28 rounded-full bg-muted animate-pulse mb-3" />
              <div class="space-y-2">
                <div class="h-3 rounded-full bg-muted animate-pulse" />
                <div class="h-3 w-4/5 rounded-full bg-muted animate-pulse" />
                <div class="h-3 w-3/5 rounded-full bg-muted animate-pulse" />
              </div>
            </div>
            <div class="px-5 pb-4 pt-2 border-t border-border mt-2">
              <div class="h-3 w-32 rounded-full bg-muted animate-pulse mb-3" />
              <div class="space-y-2">
                <div class="h-3 rounded-full bg-muted animate-pulse" />
                <div class="h-3 w-5/6 rounded-full bg-muted animate-pulse" />
                <div class="h-3 w-2/3 rounded-full bg-muted animate-pulse" />
              </div>
            </div>
          </div>
        </template>

        <!-- AI Strengths (shown if already generated) -->
        <div v-if="!generatingReport && aiStrengths" class="rounded-xl border border-border bg-emerald-50/50 dark:bg-emerald-950/20 p-5 space-y-2">
          <p class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('testResult.aiStrengths') }}</p>
          <p class="text-sm text-foreground leading-relaxed">{{ aiStrengths }}</p>
        </div>

        <!-- AI Recommendations (shown if already generated) -->
        <div v-if="!generatingReport && aiRecommendations" class="rounded-xl border border-border bg-muted/20 p-5 space-y-2">
          <p class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('testResult.aiRecommendations') }}</p>
          <p class="text-sm text-foreground leading-relaxed">{{ aiRecommendations }}</p>
        </div>

      </div>

      <!-- Theme breakdown -->
      <div v-if="themeScores && Object.keys(themeScores).length > 0" class="space-y-3">
        <p class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('testResult.themes') }}</p>
        <div class="rounded-xl border border-border overflow-hidden">
          <div
            v-for="([theme, score], i) in Object.entries(themeScores)"
            :key="theme"
            :class="i % 2 === 0 ? 'bg-secondary/50' : ''"
            class="flex items-center justify-between px-4 py-3"
          >
            <span class="text-sm font-semibold text-foreground">{{ theme }}</span>
            <div class="flex items-center gap-3">
              <div class="w-24 h-2 rounded-full bg-muted overflow-hidden">
                <div
                  :class="score >= 60 ? 'bg-emerald-500' : score >= 40 ? 'bg-amber-500' : 'bg-red-500'"
                  class="h-full rounded-full"
                  :style="{ width: score + '%' }"
                />
              </div>
              <span class="text-sm font-bold w-10 text-end">{{ Math.round(score) }}%</span>
            </div>
          </div>
        </div>
      </div>

      <!-- Actions -->
      <div class="flex flex-wrap gap-3">

        <!-- Certificate button (only if campaign passed) -->
        <button
          v-if="result.passed"
          class="flex items-center gap-2 px-4 py-2.5 rounded-lg bg-foreground text-background text-sm font-semibold hover:bg-foreground/85 transition-colors"
          @click="router.push({ name: 'CandidatCertificates' })"
        >
          <Award class="w-4 h-4" /> {{ t('testResult.viewCertificate') }}
        </button>

        <!-- Retry button: failed + has remaining attempts -->
        <button
          v-if="!result.passed && canRetry"
          class="flex items-center gap-2 px-4 py-2.5 rounded-lg bg-primary text-primary-foreground text-sm font-semibold hover:bg-primary/85 transition-colors"
          @click="retryTest"
        >
          <RefreshCcw class="w-4 h-4" /> {{ t('testResult.retry') }}
          <span v-if="result.remainingAttempts && result.remainingAttempts > 0" class="text-xs opacity-75">
            ({{ result.remainingAttempts }} {{ t('testResult.attemptsLeft') }})
          </span>
        </button>

        <!-- Generate AI Report button: failed + no retries left + no report yet -->
        <button
          v-if="!result.passed && !canRetry && !hasAiReport && !generatingReport"
          :disabled="generatingReport"
          class="flex items-center gap-2 px-4 py-2.5 rounded-lg border border-border text-sm font-semibold text-foreground hover:bg-muted/50 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          @click="generateReport"
        >
          <Sparkles class="w-4 h-4" /> {{ t('testResult.generateReport') }}
        </button>

        <!-- Back to campaign -->
        <button
          v-if="result.campaignId"
          class="flex items-center gap-2 px-4 py-2.5 rounded-lg border border-primary/50 text-sm font-semibold text-foreground hover:bg-primary/10 transition-colors"
          @click="router.push({ name: 'CandidatCampaignDetail', params: { id: result.campaignId } })"
        >
          <ArrowLeft class="w-4 h-4" /> {{ t('testResult.backToCampaign') }}
        </button>

        <!-- Back to tests -->
        <button
          class="flex items-center gap-2 px-4 py-2.5 rounded-lg border border-border text-sm font-semibold text-foreground hover:bg-muted/50 transition-colors"
          @click="router.push({ name: 'CandidatTests' })"
        >
          <ArrowLeft class="w-4 h-4" /> {{ t('testResult.backToTests') }}
        </button>

      </div>

    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useLocale } from '@/composables/useLocale'
import { getAttemptResultApi, generateReportApi, startAttemptApi } from '@/utils/api'
import type { AttemptResultItem, TerminationReason } from '@/utils/models'
import {
  CheckCircle, XCircle, CircleAlert, Award, ArrowLeft,
  RefreshCcw, Sparkles, AlertTriangle, Clock, LogOut,
} from 'lucide-vue-next'

const { t } = useLocale()
const route  = useRoute()
const router = useRouter()

const attemptId = computed(() => Number(route.params.id))

const loading         = ref(true)
const loadError       = ref<string | null>(null)
const result          = ref<AttemptResultItem | null>(null)
const generatingReport = ref(false)

// AI content — starts from result, updated after on-demand generation
const aiStrengths       = ref<string | null>(null)
const aiRecommendations = ref<string | null>(null)

// Termination reason stored by TestTaking before navigating
const terminationReason = ref<TerminationReason | null>(null)

const hasAiReport = computed(() => !!(aiStrengths.value || aiRecommendations.value))

const attemptsUsed = computed(() => {
  if (!result.value) return 0
  const max  = result.value.maxAttempts ?? 1
  const rem  = result.value.remainingAttempts ?? 0
  if (max === -1) return 0
  return max - rem
})

// Can retry: failed + remainingAttempts > 0 (or unlimited)
const canRetry = computed(() => {
  if (!result.value || result.value.passed) return false
  const rem = result.value.remainingAttempts
  return rem === -1 || (rem !== undefined && rem > 0)
})

const themeScores = computed<Record<string, number> | null>(() => {
  const raw = result.value?.report?.themeScores
  if (!raw || typeof raw !== 'object') return null
  return raw
})

onMounted(async () => {
  // Read termination reason from sessionStorage (written by TestTaking)
  const reasonRaw = sessionStorage.getItem(`reason_${attemptId.value}`)
  if (reasonRaw) {
    terminationReason.value = reasonRaw as TerminationReason
    sessionStorage.removeItem(`reason_${attemptId.value}`)
  }

  const { data, error } = await getAttemptResultApi(attemptId.value)
  if (error || !data) {
    loadError.value = error ?? 'Failed to load results'
  } else {
    result.value          = data
    aiStrengths.value     = data.report?.aiStrengths ?? null
    aiRecommendations.value = data.report?.aiRecommendations ?? null
  }
  loading.value = false
})

async function generateReport() {
  if (!result.value) return
  generatingReport.value = true
  const { data } = await generateReportApi(attemptId.value)
  generatingReport.value = false
  if (data) {
    aiStrengths.value       = data.aiStrengths
    aiRecommendations.value = data.aiRecommendations
  }
}

async function retryTest() {
  if (!result.value) return
  const campaignId       = result.value.campaignId
  const questionnaireId  = result.value.questionnaireId ?? undefined

  const { data, error } = await startAttemptApi(campaignId, questionnaireId)
  if (error || !data) return

  sessionStorage.setItem(`attempt_${data.attemptId}`, JSON.stringify(data))
  router.push({ name: 'CandidatTestTaking', params: { id: data.attemptId } })
}

function formatDate(iso?: string | null): string {
  if (!iso) return '—'
  return new Date(iso).toLocaleDateString(undefined, {
    year: 'numeric', month: 'short', day: 'numeric',
    hour: '2-digit', minute: '2-digit',
  })
}
</script>
