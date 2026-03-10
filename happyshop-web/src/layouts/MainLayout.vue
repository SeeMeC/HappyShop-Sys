<script setup>
import { useUserStore } from '../stores/user'
import { useCartStore } from '../stores/cart'
import { useRouter } from 'vue-router'
import { onMounted } from 'vue'
import { useI18n } from 'vue-i18n'
import LanguageSwitcher from '../components/LanguageSwitcher.vue'

const { t } = useI18n()
const userStore = useUserStore()
const cartStore = useCartStore()
const router = useRouter()

onMounted(() => {
  if (userStore.isLoggedIn) {
    cartStore.fetchCart()
  }
})

function handleLogout() {
  userStore.logout()
  router.push('/')
}
</script>

<template>
  <el-container style="min-height: 100vh">
    <el-header style="display: flex; align-items: center; justify-content: space-between; background: #fff; box-shadow: 0 2px 8px rgba(0,0,0,.1)">
      <div style="display: flex; align-items: center; gap: 32px">
        <h1 style="margin: 0; cursor: pointer; color: #409eff; font-size: 22px" @click="router.push('/')">{{ t('nav.brand') }}</h1>
      </div>
      <div style="display: flex; align-items: center; gap: 16px">
        <LanguageSwitcher />
        <template v-if="userStore.isLoggedIn">
          <el-badge :value="cartStore.totalCount" :hidden="!cartStore.totalCount">
            <el-button :icon="'ShoppingCart'" circle @click="router.push('/cart')" />
          </el-badge>
          <el-dropdown>
            <span style="cursor: pointer; display: flex; align-items: center; gap: 4px">
              {{ userStore.userInfo?.nickname || userStore.userInfo?.username }}
              <el-icon><ArrowDown /></el-icon>
            </span>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item @click="router.push('/profile')">{{ t('nav.profile') }}</el-dropdown-item>
                <el-dropdown-item @click="router.push('/orders')">{{ t('nav.myOrders') }}</el-dropdown-item>
                <el-dropdown-item v-if="userStore.isAdmin" divided @click="router.push('/admin')">{{ t('nav.adminPanel') }}</el-dropdown-item>
                <el-dropdown-item divided @click="handleLogout">{{ t('auth.logout') }}</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </template>
        <template v-else>
          <el-button type="primary" @click="router.push('/login')">{{ t('auth.login') }}</el-button>
          <el-button @click="router.push('/register')">{{ t('auth.register') }}</el-button>
        </template>
      </div>
    </el-header>
    <el-main style="background: #f5f5f5; padding: 20px">
      <router-view />
    </el-main>
    <el-footer style="text-align: center; color: #999; background: #fff; border-top: 1px solid #eee">
      {{ t('nav.copyright') }}
    </el-footer>
  </el-container>
</template>
