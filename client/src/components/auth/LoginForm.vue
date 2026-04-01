<script setup lang="ts">
import { reactive } from 'vue'
import { cn } from '@/lib/utils'
import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from 'reka-ui'
import { useLocale } from '@/composables/useLocale'

const { t } = useLocale() //trducteur: appelle l'Internationalisation (i18n).

const props = defineProps<{//defineProps :définir les propriétés que le composant peut recevoir de son parent. 
  className?: string // ajouter des classes CSS personnalisées au composant
  loading?: boolean //ya3rf edha l'utilisateur est en train de se connecter ou pas
  serverError?: string | null // error message from the server
}>()
//remonter les données validées du composant enfant vers le parent
const emit = defineEmits<{
  (e: 'submit', form: { username: string; password: string }): void
}>()

const form = reactive({ username: '', password: '' })
const errors = reactive({ username: '', password: '' })

function validate(): boolean {
  errors.username = ''
  errors.password = ''
  let valid = true

  if (!form.username.trim()) {      //trim()= supprimer les espaces au début et à la fin de la chaîne de caractères
    errors.username = t('auth.login.errors.emailRequired')
    valid = false
  }

  if (!form.password) {
    errors.password = t('auth.login.errors.passwordRequired')
    valid = false
  } else if (form.password.length < 6) {
    errors.password = t('auth.login.errors.passwordMinLength')
    valid = false
  }

  return valid
}
function handleSubmit() {
  if (!validate()) return     //y9os el khidma wma yaraja3 shay
  emit('submit', { ...form }) //Livraison (Success)

}

defineExpose({ //définir les méthodes+les propriétés qui seront accessibles depuis le parent .
  fill(email: string, password: string) {//remplir les champs du formulaire avec des données prédéfinies )
    form.username = email
    form.password = password
    errors.username = ''
    errors.password = ''
  },
})
</script>

<template>
  <div :class="cn('flex flex-col gap-6', props.className)">
    <Card>
      <CardHeader>
        <CardTitle>{{ t('auth.login.title') }}</CardTitle>
        <CardDescription>{{ t('auth.login.description') }}</CardDescription>
      </CardHeader>
      <CardContent>
        <form @submit.prevent="handleSubmit">
          <div class="flex flex-col gap-5">

            <!-- Email / Username -->
            <div class="grid gap-1.5">
              <Label for="email">{{ t('auth.login.emailLabel') }}</Label>
              <Input
                id="email"
                v-model="form.username"
                type="text"
                placeholder="m@example.com"
                :class="errors.username ? 'border-destructive focus-visible:ring-destructive' : ''"
                @input="errors.username = ''"
              />
              <p v-if="errors.username" class="text-xs text-destructive">{{ errors.username }}</p>
            </div>

            <!-- Password -->
            <div class="grid gap-1.5">
              <div class="flex items-center">
                <Label for="password">{{ t('auth.login.passwordLabel') }}</Label>
                <a href="#" class="ml-auto inline-block text-sm underline-offset-4 hover:underline">
                  {{ t('auth.login.forgotPassword') }}
                </a>
              </div>
              <Input
                id="password"
                v-model="form.password"
                type="password"
                :class="errors.password ? 'border-destructive focus-visible:ring-destructive' : ''"
                @input="errors.password = ''"
              />
              <p v-if="errors.password" class="text-xs text-destructive">{{ errors.password }}</p>
            </div>

            <!-- Backend / server error -->
            <p
              v-if="props.serverError"
              class="rounded-md border border-destructive/30 bg-destructive/10 px-3 py-2 text-sm text-destructive"
            >
              {{ props.serverError }}
            </p>

            <!-- Actions -->
            <div class="flex flex-col gap-3">
              <Button type="submit" :disabled="props.loading">
                {{ props.loading ? t('auth.login.loggingIn') : t('auth.login.loginButton') }}
              </Button>
              <Button variant="outline" type="button">{{ t('auth.login.loginWithGoogle') }}</Button>
            </div>

            <div class="text-center text-sm">
              {{ t('auth.login.noAccount') }}
              <a href="#" class="underline underline-offset-4">{{ t('auth.login.signup') }}</a>
            </div>
          </div>
        </form>
      </CardContent>
    </Card>
  </div>
</template>
