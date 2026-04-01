<template>
  <div class="overflow-x-hidden">

    <!-- ═══════════════════════════════════════════════════════ -->
    <!--  HERO                                                    -->
    <!-- ═══════════════════════════════════════════════════════ -->
    <section class="relative min-h-screen flex flex-col items-center justify-center pt-20 pb-16">
      <!-- Background -->
      <div class="absolute inset-0 -z-10 overflow-hidden">
        <div class="animate-orb absolute -top-40 -left-40 h-[800px] w-[800px] rounded-full opacity-20 blur-[140px] brand-gradient" />
        <div class="animate-orb-delay absolute -bottom-40 right-0 h-[700px] w-[700px] rounded-full opacity-15 blur-[120px] brand-gradient-warm" />
        <!-- Dot grid pattern -->
        <div class="absolute inset-0 [background-image:radial-gradient(circle,oklch(0.6_0.22_270/0.10)_1px,transparent_1px)] [background-size:28px_28px]" />
        <!-- Radial vignette at edges -->
        <div class="absolute inset-0 [background:radial-gradient(ellipse_80%_50%_at_50%_0%,transparent_60%,oklch(0.99_0_0/0.9)_100%)] dark:[background:radial-gradient(ellipse_80%_50%_at_50%_0%,transparent_60%,oklch(0.13_0_0/0.9)_100%)]" />
      </div>

      <!-- Text content -->
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 text-center w-full">
        <!-- Pulsing badge -->
        <div class="inline-flex items-center gap-2.5 rounded-full border border-brand/25 bg-brand/5 px-4 py-1.5 text-sm font-medium mb-10 animate-fade-in">
          <span class="relative flex h-2 w-2">
            <span class="animate-ping absolute inline-flex h-full w-full rounded-full bg-brand opacity-60" />
            <span class="relative inline-flex rounded-full h-2 w-2 bg-brand" />
          </span>
          <span class="text-muted-foreground">Anti-cheat monitoring</span>
          <span class="brand-text-gradient font-bold">v2.0 is live →</span>
        </div>

        <!-- Headline -->
        <h1 class="animate-fade-in-up text-6xl sm:text-7xl lg:text-8xl font-black tracking-tight leading-[0.9]">
          <span class="block text-foreground">{{ t('public.home.heroTitle') }}</span>
          <span class="block brand-text-gradient mt-1">{{ t('public.home.heroTitleHighlight') }}</span>
        </h1>

        <p class="mt-8 mx-auto max-w-xl text-lg sm:text-xl text-muted-foreground leading-relaxed animate-fade-in-up" style="animation-delay:120ms">
          {{ t('public.home.heroSubtitle') }}
        </p>

        <!-- CTAs -->
        <div class="mt-10 flex flex-col sm:flex-row items-center justify-center gap-4 animate-fade-in-up" style="animation-delay:220ms">
          <RouterLink to="/register">
            <Button size="lg" class="relative overflow-hidden brand-gradient text-white border-0 font-bold px-10 text-base shadow-2xl shadow-brand/25 group" style="height:3.25rem">
              <span class="relative z-10 flex items-center gap-2">
                {{ t('public.home.ctaPrimary') }}
                <ArrowRight class="h-4 w-4 group-hover:translate-x-1 transition-transform" />
              </span>
              <span class="absolute inset-0 animate-shimmer bg-linear-to-r from-transparent via-white/20 to-transparent" />
            </Button>
          </RouterLink>
          <RouterLink to="/features">
            <Button variant="outline" size="lg" class="font-semibold px-8 text-base hover:bg-muted/60" style="height:3.25rem">
              {{ t('public.home.ctaSecondary') }}
            </Button>
          </RouterLink>
        </div>

        <!-- Stats with icons -->
        <div class="mt-14 flex flex-wrap items-center justify-center gap-6 sm:gap-10 animate-fade-in-up" style="animation-delay:320ms">
          <div v-for="stat in heroStats" :key="stat.label" class="flex items-center gap-3 group">
            <div class="h-9 w-9 rounded-xl border border-brand/20 bg-brand/5 flex items-center justify-center group-hover:bg-brand/10 transition-colors">
              <component :is="stat.icon" class="h-4 w-4 text-brand" />
            </div>
            <div class="text-left">
              <div class="text-xl font-black brand-text-gradient leading-tight">{{ stat.value }}</div>
              <div class="text-xs text-muted-foreground">{{ stat.label }}</div>
            </div>
          </div>
        </div>
      </div>

      <!-- ─── Floating Product Preview ─────────────────────── -->
      <div class="relative mt-20 w-full max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 animate-fade-in-up" style="animation-delay:480ms">
        <!-- Glow underneath -->
        <div class="absolute inset-x-16 -bottom-4 h-24 brand-gradient opacity-25 blur-3xl rounded-full pointer-events-none" />

        <!-- Browser frame -->
        <div class="relative rounded-2xl border border-border/60 bg-card shadow-2xl overflow-hidden ring-1 ring-border/20">
          <!-- Chrome bar -->
          <div class="flex items-center gap-3 px-4 h-10 bg-muted/50 border-b border-border/60">
            <div class="flex gap-1.5 shrink-0">
              <div class="h-2.5 w-2.5 rounded-full bg-red-400/70" />
              <div class="h-2.5 w-2.5 rounded-full bg-yellow-400/70" />
              <div class="h-2.5 w-2.5 rounded-full bg-green-400/70" />
            </div>
            <div class="flex-1 mx-2 h-5 rounded-full bg-background/70 border border-border/50 flex items-center px-2.5 gap-2">
              <div class="h-2 w-2 rounded-full bg-green-500/50 shrink-0" />
              <span class="text-[10px] text-muted-foreground font-mono leading-none">app.candidatapp.com/dashboard</span>
            </div>
          </div>

          <!-- App UI mockup -->
          <div class="flex h-72 bg-background/95">
            <!-- Mini Sidebar -->
            <div class="w-44 border-r border-border/40 bg-card/90 flex flex-col shrink-0">
              <div class="p-3 border-b border-border/40">
                <div class="flex items-center gap-2">
                  <div class="h-5 w-5 rounded brand-gradient" />
                  <div class="h-2 w-20 rounded bg-muted" />
                </div>
              </div>
              <div class="p-2 flex-1 space-y-0.5">
                <div
                  v-for="(active, si) in [true, false, false, false, false]"
                  :key="si"
                  :class="['flex items-center gap-2 px-2.5 py-2 rounded-lg', active && 'bg-brand/10']"
                >
                  <div :class="['h-2.5 w-2.5 rounded-sm shrink-0', active ? 'brand-gradient' : 'bg-muted']" />
                  <div :class="['h-1.5 rounded flex-1', active ? 'bg-brand/25' : 'bg-muted/60']" />
                </div>
              </div>
            </div>

            <!-- Main content area -->
            <div class="flex-1 p-4 overflow-hidden">
              <!-- Stat cards row -->
              <div class="grid grid-cols-4 gap-3 mb-4">
                <div
                  v-for="(sc, si) in previewStatCards"
                  :key="si"
                  class="rounded-xl border border-border/50 bg-card p-3"
                >
                  <div class="h-1.5 w-10 rounded bg-muted mb-2" />
                  <div :class="['text-sm font-black', si === 0 && 'brand-text-gradient']">{{ sc }}</div>
                  <div class="mt-1.5 h-1 rounded bg-muted overflow-hidden">
                    <div class="h-full brand-gradient" :style="{ width: (20 + si * 22) + '%' }" />
                  </div>
                </div>
              </div>

              <!-- Chart + list row -->
              <div class="grid grid-cols-3 gap-3 h-36">
                <!-- Bar chart -->
                <div class="col-span-2 rounded-xl border border-border/50 bg-card p-3 flex flex-col">
                  <div class="h-1.5 w-16 rounded bg-muted mb-2" />
                  <div class="flex-1 flex items-end gap-1">
                    <div
                      v-for="(bh, bi) in [45, 62, 35, 80, 55, 92, 68, 85, 62, 95]"
                      :key="bi"
                      class="flex-1 rounded-t brand-gradient opacity-55"
                      :style="{ height: bh + '%' }"
                    />
                  </div>
                </div>
                <!-- Candidate list -->
                <div class="rounded-xl border border-border/50 bg-card p-3">
                  <div class="h-1.5 w-12 rounded bg-muted mb-3" />
                  <div class="space-y-2">
                    <div v-for="ri in 3" :key="ri" class="flex items-center gap-2">
                      <div class="h-4 w-4 rounded-full brand-gradient opacity-70 shrink-0" />
                      <div class="h-1.5 rounded flex-1 bg-muted/60" />
                      <span class="text-[9px] font-black brand-text-gradient">{{ 68 + ri * 8 }}%</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- ═══════════════════════════════════════════════════════ -->
    <!--  MARQUEE                                                 -->
    <!-- ═══════════════════════════════════════════════════════ -->
    <div class="border-y border-border/40 bg-muted/10 py-5 overflow-hidden">
      <p class="text-center text-[10px] font-bold uppercase tracking-[0.25em] text-muted-foreground/40 mb-4">
        Trusted by innovative teams worldwide
      </p>
      <div class="flex gap-14 animate-marquee whitespace-nowrap">
        <span
          v-for="(brand, i) in [...trustedBy, ...trustedBy]"
          :key="i"
          class="text-xs font-bold text-muted-foreground/40 uppercase tracking-widest"
        >
          {{ brand }}
        </span>
      </div>
    </div>

    <!-- ═══════════════════════════════════════════════════════ -->
    <!--  BENTO FEATURES                                          -->
    <!-- ═══════════════════════════════════════════════════════ -->
    <section class="py-32">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-20">
          <span class="text-xs font-bold uppercase tracking-[0.2em] brand-text-gradient">Platform Features</span>
          <h2 class="mt-3 text-4xl md:text-5xl font-black tracking-tight">
            {{ t('public.home.featuresTitle') }}
            <span class="brand-text-gradient"> {{ t('public.home.featuresTitleHighlight') }}</span>
          </h2>
          <p class="mt-4 text-muted-foreground text-lg max-w-xl mx-auto">{{ t('public.home.featuresSubtitle') }}</p>
        </div>

        <!-- 6-column bento grid -->
        <div class="grid grid-cols-1 md:grid-cols-6 gap-4 auto-rows-[180px]">

          <!-- Card 1: Assessments — 4 cols × 2 rows -->
          <div class="md:col-span-4 row-span-2 group relative rounded-2xl border border-border/60 bg-card overflow-hidden hover:border-brand/40 hover:shadow-2xl hover:shadow-brand/8 transition-all duration-500 p-8 flex flex-col justify-between">
            <div class="absolute inset-0 opacity-0 group-hover:opacity-100 mesh-bg transition-opacity duration-500" />
            <div class="relative">
              <div class="inline-flex h-12 w-12 rounded-xl brand-gradient items-center justify-center shadow-lg mb-5 group-hover:scale-110 transition-transform duration-300">
                <ClipboardCheck class="h-5 w-5 text-white" />
              </div>
              <h3 class="text-2xl font-black">{{ t('public.home.feature1Title') }}</h3>
              <p class="mt-2 text-muted-foreground max-w-sm leading-relaxed text-sm">{{ t('public.home.feature1Desc') }}</p>
              <div class="mt-4 flex flex-wrap gap-2">
                <span
                  v-for="tag in ['QCU / QCM', 'Anti-cheat', 'Auto-scoring', 'Timed']"
                  :key="tag"
                  class="px-2.5 py-1 rounded-full text-xs font-medium border border-border/70 text-muted-foreground hover:border-brand/30 hover:text-foreground transition-colors cursor-default"
                >
                  {{ tag }}
                </span>
              </div>
            </div>
            <!-- Question mock list -->
            <div class="relative grid grid-cols-2 gap-2">
              <div
                v-for="q in assessmentMocks"
                :key="q.text"
                :class="['rounded-xl border p-3 flex items-start gap-2 text-xs', q.ok ? 'border-green-500/25 bg-green-500/5' : 'border-red-400/25 bg-red-400/5']"
              >
                <div :class="['mt-0.5 h-4 w-4 rounded-full shrink-0 flex items-center justify-center text-[10px] font-black', q.ok ? 'bg-green-500/15 text-green-500' : 'bg-red-400/15 text-red-400']">
                  {{ q.ok ? '✓' : '✗' }}
                </div>
                <span class="text-muted-foreground leading-tight">{{ q.text }}</span>
              </div>
            </div>
          </div>

          <!-- Card 2: Analytics — 2 cols × 1 row (brand filled) -->
          <div class="md:col-span-2 row-span-1 group relative rounded-2xl brand-gradient overflow-hidden p-7 flex flex-col justify-between shadow-xl glow-brand-sm">
            <div>
              <div class="h-10 w-10 rounded-xl bg-white/20 flex items-center justify-center mb-3">
                <BarChart3 class="h-5 w-5 text-white" />
              </div>
              <h3 class="text-lg font-black text-white">{{ t('public.home.feature3Title') }}</h3>
              <p class="mt-1 text-xs text-white/70 leading-relaxed">{{ t('public.home.feature3Desc') }}</p>
            </div>
            <div class="flex items-end gap-1.5 h-10">
              <div
                v-for="(bh, bi) in [55, 80, 40, 95, 70, 60, 85]"
                :key="bi"
                class="flex-1 rounded-t bg-white/30 group-hover:bg-white/45 transition-colors duration-300"
                :style="{ height: bh + '%' }"
              />
            </div>
          </div>

          <!-- Card 3: Campaigns — 2 cols × 1 row -->
          <div class="md:col-span-2 row-span-1 group relative rounded-2xl border border-border/60 bg-card overflow-hidden hover:border-brand/40 hover:shadow-xl hover:shadow-brand/8 transition-all duration-500 p-7 flex flex-col justify-between">
            <div class="absolute inset-0 opacity-0 group-hover:opacity-100 mesh-bg transition-opacity duration-500" />
            <div class="relative">
              <div class="h-10 w-10 rounded-xl brand-gradient flex items-center justify-center shadow-lg mb-3 group-hover:scale-110 transition-transform duration-300">
                <Megaphone class="h-5 w-5 text-white" />
              </div>
              <h3 class="text-base font-black">{{ t('public.home.feature2Title') }}</h3>
            </div>
            <div class="relative space-y-1.5">
              <div v-for="c in mockCampaigns" :key="c.name" class="rounded-lg bg-muted/40 border border-border/30 p-2.5">
                <div class="flex justify-between mb-1 text-xs">
                  <span class="font-medium">{{ c.name }}</span>
                  <span class="brand-text-gradient font-bold">{{ c.pct }}%</span>
                </div>
                <div class="h-1.5 rounded-full bg-muted overflow-hidden">
                  <div class="h-full rounded-full brand-gradient" :style="{ width: c.pct + '%' }" />
                </div>
              </div>
            </div>
          </div>

          <!-- Card 4: Multi-role — 3 cols × 1 row -->
          <div class="md:col-span-3 row-span-1 group relative rounded-2xl border border-border/60 bg-card overflow-hidden hover:border-brand/40 hover:shadow-xl transition-all duration-500 p-7 flex items-center gap-6">
            <div class="absolute inset-0 opacity-0 group-hover:opacity-100 mesh-bg transition-opacity duration-500" />
            <div class="relative flex-1 min-w-0">
              <div class="h-10 w-10 rounded-xl brand-gradient flex items-center justify-center shadow-lg mb-3 group-hover:scale-110 transition-transform duration-300">
                <Users class="h-5 w-5 text-white" />
              </div>
              <h3 class="text-base font-black">Multi-Role Hierarchy</h3>
              <p class="text-xs text-muted-foreground mt-1">Admin · Company · Formateur · Candidat</p>
            </div>
            <div class="relative grid grid-cols-2 gap-2 text-xs font-bold shrink-0">
              <span class="rounded-xl brand-gradient text-white px-3 py-2 text-center shadow-sm">Admin</span>
              <span class="rounded-xl bg-muted border border-border px-3 py-2 text-center">Formateur</span>
              <span class="rounded-xl bg-muted border border-border px-3 py-2 text-center">Company</span>
              <span class="rounded-xl brand-gradient text-white px-3 py-2 text-center shadow-sm">Candidat</span>
            </div>
          </div>

          <!-- Card 5: i18n — 2 cols × 1 row -->
          <div class="md:col-span-2 row-span-1 group relative rounded-2xl border border-border/60 bg-card overflow-hidden hover:border-brand/40 transition-all duration-500 p-7 flex flex-col justify-between">
            <div class="relative">
              <div class="h-10 w-10 rounded-xl brand-gradient flex items-center justify-center shadow-lg mb-3">
                <Globe class="h-5 w-5 text-white" />
              </div>
              <h3 class="text-base font-black">Multilingual</h3>
              <p class="text-xs text-muted-foreground mt-1">EN · FR · العربية + RTL layout</p>
            </div>
            <div class="flex gap-2">
              <span class="px-3 py-1.5 rounded-full brand-gradient text-white text-xs font-bold shadow-sm">EN</span>
              <span class="px-3 py-1.5 rounded-full bg-muted border border-border text-xs font-bold">FR</span>
              <span class="px-3 py-1.5 rounded-full bg-muted border border-border text-xs font-bold dir-rtl">عر</span>
            </div>
          </div>

          <!-- Card 6: Dark/Light — 1 col × 1 row -->
          <div class="md:col-span-1 row-span-1 group relative rounded-2xl border border-border/60 bg-card overflow-hidden hover:border-brand/40 transition-all duration-500 p-7 flex flex-col justify-between">
            <div class="flex gap-2">
              <div class="h-7 w-7 rounded-full bg-foreground/90 shadow-sm" />
              <div class="h-7 w-7 rounded-full bg-muted border border-border" />
            </div>
            <div>
              <p class="text-sm font-bold">Dark & Light</p>
              <p class="text-xs text-muted-foreground mt-0.5">System-aware</p>
            </div>
          </div>

        </div>
      </div>
    </section>

    <!-- ═══════════════════════════════════════════════════════ -->
    <!--  HOW IT WORKS                                            -->
    <!-- ═══════════════════════════════════════════════════════ -->
    <section class="py-32 relative overflow-hidden">
      <div class="absolute inset-0 -z-10 mesh-bg" />
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-20">
          <span class="text-xs font-bold uppercase tracking-[0.2em] brand-text-gradient">Simple process</span>
          <h2 class="mt-3 text-4xl md:text-5xl font-black tracking-tight">{{ t('public.home.howTitle') }}</h2>
          <p class="mt-4 text-muted-foreground text-lg max-w-lg mx-auto">{{ t('public.home.howSubtitle') }}</p>
        </div>

        <div class="grid md:grid-cols-3 gap-6 relative">
          <!-- Dashed connector line -->
          <div
            class="hidden md:block absolute top-10 left-[22%] right-[22%] h-[1px]"
            style="background: linear-gradient(90deg, transparent, oklch(0.6 0.22 270 / 45%) 20%, oklch(0.6 0.22 270 / 45%) 80%, transparent)"
          />

          <div
            v-for="(step, i) in howSteps"
            :key="step.title"
            class="glass-card rounded-2xl p-8 text-center hover:scale-[1.02] transition-transform duration-300 group"
          >
            <!-- Step number -->
            <div class="relative mx-auto mb-6 h-14 w-14 rounded-2xl brand-gradient flex items-center justify-center shadow-xl border-shimmer">
              <span class="text-xl font-black text-white">{{ i + 1 }}</span>
            </div>
            <!-- Icon -->
            <div class="h-10 w-10 rounded-xl bg-muted/60 border border-border/60 flex items-center justify-center mx-auto mb-4 group-hover:bg-brand/10 group-hover:border-brand/30 transition-colors">
              <component :is="step.icon" class="h-5 w-5 text-muted-foreground group-hover:text-brand transition-colors" />
            </div>
            <h3 class="text-lg font-black mb-3">{{ step.title }}</h3>
            <p class="text-muted-foreground text-sm leading-relaxed">{{ step.desc }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- ═══════════════════════════════════════════════════════ -->
    <!--  TESTIMONIALS                                            -->
    <!-- ═══════════════════════════════════════════════════════ -->
    <section class="py-32">
      <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div class="text-center mb-20">
          <span class="text-xs font-bold uppercase tracking-[0.2em] brand-text-gradient">Social proof</span>
          <h2 class="mt-3 text-4xl md:text-5xl font-black tracking-tight">
            {{ t('public.home.testimonialsTitle') }}
          </h2>
        </div>

        <div class="grid md:grid-cols-3 gap-6">
          <div
            v-for="(testimonial, i) in testimonials"
            :key="testimonial.author"
            :class="[
              'group relative rounded-2xl border bg-card p-8 flex flex-col transition-all duration-500 hover:-translate-y-1',
              i === 1
                ? 'md:-translate-y-4 border-brand/30 shadow-xl shadow-brand/10 hover:shadow-2xl hover:shadow-brand/12'
                : 'border-border/60 hover:border-brand/40 hover:shadow-2xl hover:shadow-brand/8',
            ]"
          >
            <!-- Gradient top bar for center card -->
            <div v-if="i === 1" class="absolute top-0 inset-x-0 h-0.5 brand-gradient rounded-t-2xl" />
            <!-- Large quote mark -->
            <div class="text-5xl leading-none font-black brand-text-gradient opacity-25 -mt-2 mb-4">"</div>
            <blockquote class="text-foreground/85 leading-relaxed flex-1 text-sm">{{ testimonial.quote }}</blockquote>
            <!-- Stars -->
            <div class="mt-6 flex gap-1 mb-5">
              <Star v-for="s in 5" :key="s" class="h-4 w-4 fill-yellow-400 text-yellow-400" />
            </div>
            <!-- Author -->
            <div class="flex items-center gap-3">
              <div class="h-10 w-10 rounded-full brand-gradient flex items-center justify-center text-white font-black text-sm shadow-md shrink-0">
                {{ testimonial.author.charAt(0) }}
              </div>
              <div>
                <div class="font-bold text-sm">{{ testimonial.author }}</div>
                <div class="text-xs text-muted-foreground">{{ testimonial.role }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- ═══════════════════════════════════════════════════════ -->
    <!--  FINAL CTA                                               -->
    <!-- ═══════════════════════════════════════════════════════ -->
    <section class="py-32">
      <div class="mx-auto max-w-5xl px-4 sm:px-6 lg:px-8">
        <div class="relative rounded-3xl overflow-hidden">
          <!-- Solid brand gradient background -->
          <div class="absolute inset-0 brand-gradient" />
          <!-- Mesh overlay for texture -->
          <div class="absolute inset-0 [background:radial-gradient(ellipse_60%_80%_at_0%_100%,oklch(1_0_0/0.08),transparent),radial-gradient(ellipse_50%_70%_at_100%_0%,oklch(1_0_0/0.10),transparent)]" />
          <!-- Decorative orbs -->
          <div class="absolute -top-24 -right-24 h-64 w-64 bg-white/10 rounded-full blur-3xl pointer-events-none" />
          <div class="absolute -bottom-24 -left-24 h-56 w-56 bg-white/10 rounded-full blur-3xl pointer-events-none" />

          <div class="relative px-10 py-20 md:px-24 md:py-24 text-center">
            <h2 class="text-4xl md:text-5xl font-black tracking-tight text-white">
              {{ t('public.home.ctaTitle') }}
            </h2>
            <p class="mt-4 text-white/70 text-lg max-w-md mx-auto leading-relaxed">
              {{ t('public.home.ctaSubtitle') }}
            </p>
            <div class="mt-10 flex flex-col sm:flex-row items-center justify-center gap-4">
              <RouterLink to="/register">
                <Button
                  size="lg"
                  class="bg-white text-foreground font-bold px-10 text-base shadow-2xl hover:bg-white/95 transition-all border-0"
                  style="height:3.25rem"
                >
                  {{ t('public.home.ctaButton') }}
                  <ArrowRight class="ml-2 h-4 w-4" />
                </Button>
              </RouterLink>
              <RouterLink to="/pricing">
                <Button
                  size="lg"
                  variant="ghost"
                  class="text-white hover:bg-white/15 font-semibold px-8 border border-white/30 hover:border-white/50"
                  style="height:3.25rem"
                >
                  View Pricing
                </Button>
              </RouterLink>
            </div>
          </div>
        </div>
      </div>
    </section>

  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import {
  ArrowRight, ClipboardCheck, Megaphone, BarChart3, Users, Globe, Star,
  Building2, UserCheck, Layers,
} from 'lucide-vue-next'
import { Button } from '@/components/ui/button'
import { useLocale } from '@/composables/useLocale'

const { t } = useLocale()

const heroStats = computed(() => [
  { value: '200+', label: t('public.home.statsCompanies'), icon: Building2 },
  { value: '15K+', label: t('public.home.statsCandidates'), icon: UserCheck },
  { value: '1,200+', label: t('public.home.statsTests'), icon: Layers },
  { value: '92%', label: t('public.home.statsPassRate'), icon: BarChart3 },
])

const previewStatCards = ['247', '1.2K', '94%', '12']

const trustedBy = [
  'TechVision  •', 'InnoGroup  •', 'GlobalHR  •', 'NexaTech  •', 'BrightHire  •',
  'TalentFirst  •', 'PeakRecruit  •', 'FutureTalent  •',
]

const assessmentMocks = [
  { text: 'Time complexity of binary search?', ok: true },
  { text: 'Which HTTP method for updates?', ok: true },
  { text: 'True or false: REST is stateful', ok: false },
  { text: 'Select all SOLID principles', ok: true },
]

const mockCampaigns = [
  { name: 'Frontend Dev', pct: 82 },
  { name: 'UX Designer', pct: 64 },
  { name: 'Backend Eng', pct: 91 },
]

const howSteps = computed(() => [
  { title: t('public.home.how1Title'), desc: t('public.home.how1Desc'), icon: ClipboardCheck },
  { title: t('public.home.how2Title'), desc: t('public.home.how2Desc'), icon: Megaphone },
  { title: t('public.home.how3Title'), desc: t('public.home.how3Desc'), icon: BarChart3 },
])

const testimonials = computed(() => [
  {
    quote: t('public.home.testimonial1'),
    author: t('public.home.testimonial1Author'),
    role: t('public.home.testimonial1Role'),
  },
  {
    quote: t('public.home.testimonial2'),
    author: t('public.home.testimonial2Author'),
    role: t('public.home.testimonial2Role'),
  },
  {
    quote: t('public.home.testimonial3'),
    author: t('public.home.testimonial3Author'),
    role: t('public.home.testimonial3Role'),
  },
])
</script>
