<template>
  <div class="space-y-8 max-w-5xl">

    <!-- ── Company Logo Dialog ──────────────────────────────────────────── -->
    <DialogRoot v-model:open="isLogoDialogOpen" @update:open="v => { if (!v) cancelDialog(logoDropzoneRef) }">
      <DialogPortal>
        <DialogOverlay class="fixed inset-0 z-50 bg-black/60 backdrop-blur-sm data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0" />
        <DialogContent class="fixed left-1/2 top-1/2 z-50 w-full max-w-md -translate-x-1/2 -translate-y-1/2 rounded-xl border border-border bg-background shadow-xl focus:outline-none data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0 data-[state=closed]:zoom-out-95 data-[state=open]:zoom-in-95 duration-200">
          <div class="flex items-start justify-between px-6 pt-6 pb-5 border-b border-border">
            <div>
              <DialogTitle class="text-base font-black text-foreground">{{ t('companyPanel.settings.logoDialog.title') }}</DialogTitle>
              <DialogDescription class="text-xs text-muted-foreground mt-1">{{ t('companyPanel.settings.logoDialog.desc') }}</DialogDescription>
            </div>
            <DialogClose class="rounded-lg p-1.5 text-muted-foreground hover:bg-muted hover:text-foreground transition-colors focus:outline-none">
              <X class="w-4 h-4" />
            </DialogClose>
          </div>
          <div class="p-6 space-y-5">
            <FileDropzone
              ref="logoDropzoneRef"
              v-model="pendingLogoFiles"
              accept="image/png,image/jpeg,image/svg+xml,image/webp"
              :max-size-mb="2"
              height="md"
              :drop-label="t('companyPanel.settings.logoDialog.dropOrClick')"
              :drop-now-label="t('companyPanel.settings.logoDialog.dropNow')"
            />
            <div class="flex items-center gap-3">
              <div class="flex-1 h-px bg-border" />
              <span class="text-xs text-muted-foreground font-medium">{{ t('companyPanel.settings.logoDialog.or') }}</span>
              <div class="flex-1 h-px bg-border" />
            </div>
            <Button variant="outline" class="w-full gap-2" @click="logoDropzoneRef?.open()">
              <FolderOpen class="w-4 h-4" /> {{ t('companyPanel.settings.logoDialog.browse') }}
            </Button>
          </div>
          <div class="flex items-center justify-end gap-3 px-6 pb-6 pt-2 border-t border-border">
            <DialogClose as-child>
              <Button variant="outline" @click="cancelDialog(logoDropzoneRef)">{{ t('common.cancel') }}</Button>
            </DialogClose>
            <Button :disabled="pendingLogoFiles.length === 0" @click="applyLogo" class="gap-2">
              <CheckCircle class="w-4 h-4" /> {{ t('companyPanel.settings.logoDialog.apply') }}
            </Button>
          </div>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>

    <!-- Header -->
    <div>
      <p class="text-[11px] font-bold uppercase tracking-widest text-muted-foreground mb-1">{{ t('companyPanel.settings.subtitle') }}</p>
      <h1 class="text-3xl font-black tracking-tight text-foreground">{{ t('companyPanel.settings.title') }}</h1>
    </div>

    <MyAccountSection @saved="toast" />


    <!-- ── Company Profile ───────────────────────────────────────────────── -->
    <div class="rounded-xl border border-border bg-secondary">
      <div class="px-6 py-5 border-b border-border">
        <h2 class="text-sm font-black uppercase tracking-wider text-foreground">{{ t('companyPanel.settings.companyProfile') }}</h2>
        <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.companyProfileDesc') }}</p>
      </div>
      <div class="p-6 space-y-6">

        <!-- Logo Row -->
        <div class="flex items-center gap-5">
          <div class="relative shrink-0 group">
            <div class="w-20 h-20 rounded-2xl border-2 border-border bg-muted flex items-center justify-center overflow-hidden shadow-sm">
              <img v-if="logoUrl" :src="logoUrl" alt="Company logo" class="w-full h-full object-contain" />
              <span v-else class="text-3xl font-black text-foreground select-none">{{ form.name.charAt(0) }}</span>
            </div>
            <button @click="isLogoDialogOpen = true"
              class="absolute inset-0 rounded-2xl flex items-center justify-center bg-black/50 opacity-0 group-hover:opacity-100 transition-opacity">
              <Camera class="w-5 h-5 text-white" />
            </button>
          </div>
          <div class="space-y-2">
            <p class="text-sm font-semibold text-foreground">{{ t('companyPanel.settings.logo') }}</p>
            <p class="text-xs text-muted-foreground">{{ t('companyPanel.settings.logoHint') }}</p>
            <div class="flex items-center gap-2 pt-1">
              <Button size="sm" variant="outline" class="gap-1.5 h-8 text-xs" @click="isLogoDialogOpen = true">
                <Pencil class="w-3.5 h-3.5" />
                {{ logoUrl ? t('companyPanel.settings.changeLogo') : t('companyPanel.settings.uploadLogo') }}
              </Button>
              <Button v-if="logoUrl" size="sm" variant="ghost" class="gap-1.5 h-8 text-xs text-red-600 hover:text-red-600 hover:bg-red-50 dark:hover:bg-red-950/30" @click="logoUrl = null">
                <Trash2 class="w-3.5 h-3.5" /> {{ t('companyPanel.settings.removeLogo') }}
              </Button>
            </div>
          </div>
        </div>

        <div class="h-px bg-border" />

        <!-- Fields Grid -->
        <div class="grid grid-cols-1 md:grid-cols-2 gap-5">
          <div class="space-y-2">
            <label class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.settings.companyName') }}</label>
            <div class="relative">
              <Building2 class="absolute start-3 top-1/2 -translate-y-1/2 w-4 h-4 text-muted-foreground" />
              <Input v-model="form.name" class="ps-9 h-10" />
            </div>
          </div>
          <div class="space-y-2">
            <label class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.settings.industry') }}</label>
            <Select v-model="form.industry">
              <SelectTrigger class="h-10">
                <div class="flex items-center gap-2">
                  <Briefcase class="w-4 h-4 text-muted-foreground shrink-0" />
                  <SelectValue :placeholder="t('companyPanel.settings.industryPlaceholder')" />
                </div>
              </SelectTrigger>
              <SelectContent>
                <SelectItem v-for="ind in industries" :key="ind" :value="ind">{{ ind }}</SelectItem>
              </SelectContent>
            </Select>
          </div>
          <div class="space-y-2">
            <label class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.settings.website') }}</label>
            <div class="relative">
              <Globe class="absolute start-3 top-1/2 -translate-y-1/2 w-4 h-4 text-muted-foreground" />
              <Input v-model="form.website" class="ps-9 h-10" placeholder="techcorp.com" />
            </div>
          </div>
          <div class="space-y-2">
            <label class="text-xs font-bold uppercase tracking-wider text-muted-foreground">{{ t('companyPanel.settings.contactEmail') }}</label>
            <div class="relative">
              <Mail class="absolute start-3 top-1/2 -translate-y-1/2 w-4 h-4 text-muted-foreground" />
              <Input v-model="form.contactEmail" type="email" class="ps-9 h-10" />
            </div>
          </div>
        </div>

        <Transition
          enter-active-class="transition-all duration-300 ease-out"
          enter-from-class="opacity-0 translate-y-3"
          leave-active-class="transition-all duration-200 ease-in"
          leave-to-class="opacity-0 translate-y-3"
        >
          <div v-if="isDirty" class="flex items-center justify-between pt-3 border-t border-border">
            <p class="text-xs text-muted-foreground">{{ t('companyPanel.settings.unsavedChanges') }}</p>
            <Button @click="saveProfile" class="gap-2">
              <Save class="w-4 h-4" /> {{ t('companyPanel.settings.saveChanges') }}
            </Button>
          </div>
        </Transition>
      </div>
    </div>

    <!-- ── Notifications ─────────────────────────────────────────────────── -->
    <div class="rounded-xl border border-border bg-secondary">
      <div class="px-6 py-5 border-b border-border">
        <h2 class="text-sm font-black uppercase tracking-wider text-foreground">{{ t('companyPanel.settings.notifications') }}</h2>
        <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.notificationsDesc') }}</p>
      </div>
      <div class="divide-y divide-border">
        <div class="flex items-center justify-between px-6 py-4">
          <div>
            <p class="text-sm font-semibold text-foreground">{{ t('companyPanel.settings.inviteEmails') }}</p>
            <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.inviteEmailsDesc') }}</p>
          </div>
          <ToggleSwitch v-model="notif.invite" />
        </div>
        <div class="flex items-center justify-between px-6 py-4">
          <div>
            <p class="text-sm font-semibold text-foreground">{{ t('companyPanel.settings.resultEmails') }}</p>
            <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.resultEmailsDesc') }}</p>
          </div>
          <ToggleSwitch v-model="notif.results" />
        </div>
        <div class="flex items-center justify-between px-6 py-4">
          <div>
            <p class="text-sm font-semibold text-foreground">{{ t('companyPanel.settings.reminderEmails') }}</p>
            <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.reminderEmailsDesc') }}</p>
          </div>
          <ToggleSwitch v-model="notif.reminders" />
        </div>
      </div>
    </div>

    <!-- ── Security / Test Settings ──────────────────────────────────────── -->
    <div class="rounded-xl border border-border bg-secondary">
      <div class="px-6 py-5 border-b border-border">
        <h2 class="text-sm font-black uppercase tracking-wider text-foreground">{{ t('companyPanel.settings.security') }}</h2>
        <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.securityDesc') }}</p>
      </div>
      <div class="divide-y divide-border">
        <div class="flex items-center justify-between px-6 py-4">
          <div>
            <p class="text-sm font-semibold text-foreground">{{ t('companyPanel.settings.allowTabSwitch') }}</p>
            <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.allowTabSwitchDesc') }}</p>
          </div>
          <ToggleSwitch v-model="security.allowTabSwitch" />
        </div>
        <div class="flex items-center justify-between px-6 py-4">
          <div>
            <p class="text-sm font-semibold text-foreground">{{ t('companyPanel.settings.maxAttempts') }}</p>
            <p class="text-xs text-muted-foreground mt-0.5">{{ t('companyPanel.settings.maxAttemptsDesc') }}</p>
          </div>
          <Select v-model="security.maxAttempts">
            <SelectTrigger class="h-8 w-20 text-xs"><SelectValue /></SelectTrigger>
            <SelectContent>
              <SelectItem value="1">1</SelectItem>
              <SelectItem value="2">2</SelectItem>
              <SelectItem value="3">3</SelectItem>
              <SelectItem value="5">5</SelectItem>
              <SelectItem value="10">10</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>
    </div>

    <!-- Saved Toast -->
    <Transition
      enter-from-class="opacity-0 translate-y-2"
      enter-active-class="transition-all duration-200"
      leave-to-class="opacity-0 translate-y-2"
      leave-active-class="transition-all duration-200"
    >
      <div v-if="showSaved" class="fixed bottom-6 end-6 z-50 flex items-center gap-2 px-4 py-3 rounded-xl bg-foreground text-background text-sm font-semibold shadow-lg">
        <CheckCircle class="w-4 h-4" /> {{ t('companyPanel.settings.savedSuccessfully') }}
      </div>
    </Transition>

  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { DialogRoot, DialogPortal, DialogOverlay, DialogContent, DialogTitle, DialogDescription, DialogClose } from 'reka-ui'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select'
import FileDropzone from '@/components/common/FileDropzone.vue'
import { useLocale } from '@/composables/useLocale'
import MyAccountSection from '@/components/common/MyAccountSection.vue'
import ToggleSwitch from '@/components/campaign/builder/ToggleSwitch.vue'
import {
  Building2, Briefcase, Globe, Mail, Save, CheckCircle, X,
  FolderOpen, Camera, Pencil, Trash2
} from 'lucide-vue-next'

const { t } = useLocale()

// ── Dropzone refs + shared helpers ─────────────────────────────────────────
interface DropzoneRef { clear: () => void; open: () => void }
const logoDropzoneRef  = ref<DropzoneRef | null>(null)

function cancelDialog(dz: DropzoneRef | null) { dz?.clear() }

function fileToDataUrl(file: File): Promise<string> {
  return new Promise(resolve => {
    const reader = new FileReader()
    reader.onload = e => resolve(e.target?.result as string)
    reader.readAsDataURL(file)
  })
}

// ── Company Logo ───────────────────────────────────────────────────────────
const isLogoDialogOpen = ref(false)
const logoUrl          = ref<string | null>(null)
const pendingLogoFiles = ref<File[]>([])

async function applyLogo() {
  const file = pendingLogoFiles.value[0]
  if (file) logoUrl.value = await fileToDataUrl(file)
  pendingLogoFiles.value = []
  logoDropzoneRef.value?.clear()
  isLogoDialogOpen.value = false
}

// ── Company Form ───────────────────────────────────────────────────────────
const showSaved = ref(false)

const industries = [
  'Technology', 'Finance', 'Healthcare', 'Education', 'Retail',
  'Manufacturing', 'Consulting', 'Marketing', 'Legal', 'Real Estate',
  'Logistics', 'Energy', 'Media', 'Hospitality', 'Other',
]

const INITIAL   = { name: 'TechCorp', industry: 'Technology', website: 'techcorp.com', contactEmail: 'admin@techcorp.com' }
const form      = reactive({ ...INITIAL })
const original  = reactive({ ...INITIAL })

const isDirty = computed(() =>
  form.name !== original.name || form.industry !== original.industry ||
  form.website !== original.website || form.contactEmail !== original.contactEmail
)

const notif    = reactive({ invite: true, results: true, reminders: false })
const security = reactive({ allowTabSwitch: false, maxAttempts: '3' })

// ── Actions ────────────────────────────────────────────────────────────────
function toast() {
  showSaved.value = true
  setTimeout(() => { showSaved.value = false }, 2500)
}

function saveProfile() { Object.assign(original, { ...form }); toast() }
</script>
