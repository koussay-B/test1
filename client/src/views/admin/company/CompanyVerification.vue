<template>
  <Card class="bg-card shadow-sm border-border overflow-hidden">
    <CardHeader class="flex flex-row items-center justify-between border-b bg-muted/20 pb-4">
      <div class="space-y-1">
        <CardTitle class="text-2xl font-black tracking-tight">Company Verification</CardTitle>
        <CardDescription>Review and approve company registration requests.</CardDescription>
      </div>
      <div class="flex items-center gap-2">
        <span class="bg-yellow-100 text-yellow-700 px-3 py-1 rounded-full text-xs font-black border border-yellow-200">
          3 Pending
        </span>
      </div>
    </CardHeader>
    <CardContent class="p-0">
      <div class="overflow-x-auto">
        <table class="w-full text-left">
          <thead class="bg-muted/50 text-muted-foreground text-xs uppercase tracking-widest font-bold">
            <tr>
              <th class="px-8 py-5">Company</th>
              <th class="px-8 py-5">Submitted</th>
              <th class="px-8 py-5">Documents</th>
              <th class="px-8 py-5 text-right">Actions</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-border text-sm">
            <tr v-for="i in 3" :key="i" class="hover:bg-muted/30 transition-colors group">
              <td class="px-8 py-5 flex items-center gap-4 text-foreground font-semibold">
                <div class="w-10 h-10 rounded-xl bg-yellow-100 flex items-center justify-center border border-yellow-200">
                  <BadgeCheck class="w-5 h-5 text-yellow-600" />
                </div>
                <div class="flex flex-col">
                  <span>Pending Co. {{ i }}</span>
                  <span class="text-xs text-muted-foreground font-normal">pending{{ i }}@company.com</span>
                </div>
              </td>
              <td class="px-8 py-5 text-muted-foreground">{{ i }} day{{ i > 1 ? 's' : '' }} ago</td>
              <td class="px-8 py-5">
                <span class="text-xs font-bold text-muted-foreground">{{ i + 1 }} files uploaded</span>
              </td>
              <td class="px-8 py-5 text-right flex items-center justify-end gap-2">
                <Button size="sm" class="font-bold bg-green-600 hover:bg-green-700 text-white">
                  <CheckCircle class="w-3 h-3 mr-1" /> Approve
                </Button>
                <Button variant="outline" size="sm" class="font-bold text-red-600 border-red-200 hover:bg-red-50">
                  <XCircle class="w-3 h-3 mr-1" /> Reject
                </Button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </CardContent>
  </Card>
</template>

<script setup lang="ts">
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { BadgeCheck, CheckCircle, XCircle } from 'lucide-vue-next';
</script>
