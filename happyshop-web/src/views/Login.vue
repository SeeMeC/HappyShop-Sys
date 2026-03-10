<script setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useUserStore } from '../stores/user'
import { ElMessage } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const router = useRouter()
const route = useRoute()
const userStore = useUserStore()
const loading = ref(false)
const form = ref({ username: '', password: '' })

async function handleLogin() {
  if (!form.value.username || !form.value.password) {
    ElMessage.warning(t('auth.fillAllFields'))
    return
  }
  loading.value = true
  try {
    await userStore.login(form.value)
    ElMessage.success(t('auth.loginSuccess'))
    router.push(route.query.redirect || '/')
  } catch { } finally {
    loading.value = false
  }
}
</script>

<template>
  <div style="min-height: 100vh; display: flex; align-items: center; justify-content: center; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%)">
    <el-card style="width: 400px" shadow="always">
      <h2 style="text-align: center; margin: 0 0 24px; color: #409eff">{{ t('auth.loginTitle') }}</h2>
      <el-form @submit.prevent="handleLogin">
        <el-form-item>
          <el-input v-model="form.username" :placeholder="t('auth.username')" prefix-icon="User" size="large" />
        </el-form-item>
        <el-form-item>
          <el-input v-model="form.password" type="password" :placeholder="t('auth.password')" prefix-icon="Lock" size="large" show-password @keyup.enter="handleLogin" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="large" style="width: 100%" :loading="loading" @click="handleLogin">{{ t('auth.login') }}</el-button>
        </el-form-item>
      </el-form>
      <div style="text-align: center">
        <span style="color: #999">{{ t('auth.noAccount') }} </span>
        <el-link type="primary" @click="router.push('/register')">{{ t('auth.register') }}</el-link>
      </div>
    </el-card>
  </div>
</template>
