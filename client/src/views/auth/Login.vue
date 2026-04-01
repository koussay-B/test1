<script setup lang="ts">
import { ref } from 'vue'
import { useAuthStore } from '@/store/authStore'
import { useRouter } from 'vue-router'
import { Home } from 'lucide-vue-next'
import ThemeToggle from '@/components/common/ThemeToggle.vue'
import LanguageSwitcher from '@/components/common/LanguageSwitcher.vue'
import LoginForm from '@/components/auth/LoginForm.vue'
import DevUserPanel from '@/components/auth/DevUserPanel.vue'

const authStore = useAuthStore()
const router = useRouter()

const loginFormRef = ref<InstanceType<typeof LoginForm> | null>(null)

async function handleLogin(form: { username: string; password: string }) {
  const result = await authStore.login(form)
  if (result.success) {
    router.push(result.redirectUrl || '/')
  }
}

function handleDevFill({ email, password }: { email: string; password: string }) {
  loginFormRef.value?.fill(email, password)
}

const isDev = import.meta.env.DEV
</script>

<template>
  <div class="relative flex min-h-svh w-full items-center justify-center p-6 md:p-10">
    <!-- Top Left Actions -->
    <div class="absolute top-6 left-6 flex items-center gap-2 z-50">
      <RouterLink 
        to="/" 
        class="h-8 w-8 rounded-lg border border-border bg-background flex items-center justify-center hover:bg-muted transition-colors"
        title="Home"
        variant="sm"
      >
        <Home class="h-4 w-4" />
      </RouterLink>

    </div>

    <!-- Top Right Actions -->
    <div class="absolute top-6 right-6 flex items-center gap-2 z-50">
      <LanguageSwitcher />
      <ThemeToggle />
    </div>

    <div class="w-full max-w-sm">
      <LoginForm
        ref="loginFormRef"
        :loading="authStore.state.loading"
        :server-error="authStore.state.error"
        @submit="handleLogin"
      />
    </div>
  </div>
  <DevUserPanel v-if="isDev" @fill="handleDevFill" />
</template>
