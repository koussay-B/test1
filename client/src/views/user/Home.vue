<template>
  <div class="space-y-10">
    <section class="relative bg-primary rounded-[2.5rem] p-12 text-primary-foreground shadow-2xl shadow-primary/20 overflow-hidden">
      <div class="absolute top-0 right-0 w-64 h-64 bg-white/10 rounded-full -translate-y-12 translate-x-12 blur-3xl"></div>
      <div class="relative z-10 max-w-2xl">
        <h1 class="text-5xl font-black mb-4 tracking-tighter italic">Hello, {{ authStore.state.user?.userName }}!</h1>
        <p class="text-primary-foreground/80 text-xl font-medium leading-relaxed">
          Welcome to your personalized dashboard. Your workspace is ready and synchronized.
        </p>
        <div class="flex gap-4 mt-8">
           <Button variant="secondary" size="lg" class="font-bold shadow-lg">Get Started</Button>
           <Button variant="outline" size="lg" class="bg-transparent text-primary-foreground border-white/20 hover:bg-white/10 font-bold">Documentation</Button>
        </div>
      </div>
    </section>

    <div class="grid grid-cols-1 lg:grid-cols-2 gap-8">
      <!-- Quick Stats -->
      <Card class="bg-card shadow-sm border-border p-8 rounded-3xl">
        <CardHeader class="p-0 mb-6">
          <CardTitle class="text-2xl font-black tracking-tight">Recent Activity</CardTitle>
          <CardDescription>Stay updated with your latest account events.</CardDescription>
        </CardHeader>
        <CardContent class="p-0 space-y-4">
          <div v-for="i in 3" :key="i" class="flex items-center gap-4 p-5 rounded-2xl bg-muted/30 border border-border/50 group hover:bg-muted/50 transition-all">
            <div class="w-10 h-10 rounded-xl bg-primary/10 flex items-center justify-center text-primary">
              <Activity class="w-5 h-5" />
            </div>
            <div class="flex flex-col">
              <span class="text-sm font-bold text-foreground italic">Logged in from Paris</span>
              <span class="text-xs text-muted-foreground">Today at 10:24 AM</span>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useAuthStore } from '@/store/authStore';
import { Button } from '@/components/ui/button';
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Activity } from 'lucide-vue-next';

const authStore = useAuthStore();
</script>

