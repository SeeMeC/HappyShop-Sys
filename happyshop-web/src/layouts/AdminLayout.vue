<script setup>
import { useUserStore } from '../stores/user'
import { useRouter, useRoute } from 'vue-router'
import { useI18n } from 'vue-i18n'
import LanguageSwitcher from '../components/LanguageSwitcher.vue'

const { t } = useI18n()
const userStore = useUserStore()
const router = useRouter()
const route = useRoute()

function handleLogout() {
  userStore.logout()
  router.push('/')
}
</script>

<template>
  <el-container style="min-height: 100vh">
    <el-aside width="220px" style="background: #304156">
      <div style="padding: 20px; text-align: center">
        <h2 style="color: #fff; margin: 0; cursor: pointer" @click="router.push('/admin')">{{ t('nav.brand') }}</h2>
        <p style="color: #bfcbd9; font-size: 12px; margin: 4px 0 0">{{ t('nav.adminPanel') }}</p>
      </div>
      <el-menu
        :default-active="route.path"
        router
        background-color="#304156"
        text-color="#bfcbd9"
        active-text-color="#409eff"
      >
        <el-menu-item index="/admin">
          <el-icon><DataAnalysis /></el-icon>
          <span>{{ t('admin.dashboard.title') }}</span>
        </el-menu-item>
        <el-menu-item index="/admin/products">
          <el-icon><Goods /></el-icon>
          <span>{{ t('admin.products.title') }}</span>
        </el-menu-item>
        <el-menu-item index="/admin/categories">
          <el-icon><Menu /></el-icon>
          <span>{{ t('admin.categories.title') }}</span>
        </el-menu-item>
        <el-menu-item index="/admin/orders">
          <el-icon><List /></el-icon>
          <span>{{ t('admin.orders.title') }}</span>
        </el-menu-item>
      </el-menu>
    </el-aside>
    <el-container>
      <el-header style="display: flex; align-items: center; justify-content: space-between; background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,.05)">
        <span></span>
        <div style="display: flex; align-items: center; gap: 16px">
          <LanguageSwitcher />
          <el-button text @click="router.push('/')">{{ t('nav.backToShop') }}</el-button>
          <el-dropdown>
            <span style="cursor: pointer">{{ userStore.userInfo?.username }}</span>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item @click="handleLogout">{{ t('auth.logout') }}</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
      </el-header>
      <el-main style="background: #f0f2f5; padding: 20px">
        <router-view />
      </el-main>
    </el-container>
  </el-container>
</template>
