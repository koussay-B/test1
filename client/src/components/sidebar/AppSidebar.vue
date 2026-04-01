<template>
  <!-- AppSidebar: composable sidebar that takes routes as props. Reusable across Admin and User layouts. -->
  <Sidebar collapsible="icon" v-bind="$attrs">

    <!-- ── Header: Brand ── -->
    <SidebarHeader>
      <SidebarMenu>
        <SidebarMenuItem>
          <SidebarMenuButton size="lg" as-child>
            <router-link :to="brandUrl">
              <div class="flex aspect-square size-8 items-center justify-center rounded-lg bg-sidebar-primary text-sidebar-primary-foreground">
                <component :is="brandIcon" class="size-4" />
              </div>
              <div class="grid flex-1 text-left text-sm leading-tight">
                <span class="truncate font-semibold">{{ brandName }}</span>
                <span class="truncate text-xs text-muted-foreground">{{ brandSubtitle }}</span>
              </div>
            </router-link>
          </SidebarMenuButton>
        </SidebarMenuItem>
      </SidebarMenu>
    </SidebarHeader>

    <!-- ── Content ── -->
    <SidebarContent>
      <!-- Main nav (with optional collapsible sub-items) -->
      <NavMain :items="navMain" :label="platformLabel" />

      <!-- Optional projects section -->
      <NavProjects v-if="navProjects?.length" :projects="navProjects" />

      <!-- Secondary nav pinned to bottom -->
      <NavSecondary
        v-if="navSecondary?.length"
        :items="navSecondary"
        class="mt-auto"
      />
    </SidebarContent>

    <!-- ── Footer: user dropdown ── -->
    <SidebarFooter>
      <NavUser />
    </SidebarFooter>

    <SidebarRail />
  </Sidebar>
</template>

<script setup lang="ts">
import type { Component } from 'vue';
import { LayoutDashboard } from 'lucide-vue-next';
import {
  Sidebar, SidebarContent, SidebarFooter,
  SidebarHeader, SidebarMenu, SidebarMenuButton,
  SidebarMenuItem, SidebarRail,
} from '@/components/ui/sidebar';

import type { SidebarData } from './types';
import NavMain from './NavMain.vue';
import NavProjects from './NavProjects.vue';
import NavSecondary from './NavSecondary.vue';
import NavUser from './NavUser.vue';

// ── Props ────────────────────────────────────────────────
const props = withDefaults(defineProps<SidebarData & {
  brandName?: string
  brandSubtitle?: string
  brandIcon?: Component
  brandUrl?: string
}>(), {
  brandName: 'My App',
  brandSubtitle: 'Workspace',
  brandUrl: '/',
  brandIcon: () => LayoutDashboard,
  platformLabel: 'Platform',
})


</script>
