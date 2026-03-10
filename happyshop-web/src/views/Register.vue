<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../stores/user'
import { ElMessage } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const router = useRouter()
const userStore = useUserStore()
const loading = ref(false)
const form = ref({ username: '', email: '', password: '', confirmPassword: '' })

async function handleRegister() {
  if (!form.value.username || !form.value.email || !form.value.password) {
    ElMessage.warning(t('auth.fillAllFields'))
    return
  }
  if (form.value.password !== form.value.confirmPassword) {
    ElMessage.warning(t('auth.passwordMismatch'))
    return
  }
  loading.value = true
  try {
    await userStore.register({ username: form.value.username, email: form.value.email, password: form.value.password })
    ElMessage.success(t('auth.registerSuccess'))
    router.push('/')
  } catch { } finally {
    loading.value = false
  }
}
</script>

<template>
  <div style="min-height: 100vh; display: flex; align-items: center; justify-content: center; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%)">
    <el-card style="width: 400px" shadow="always">
      <h2 style="text-align: center; margin: 0 0 24px; color: #409eff">{{ t('auth.createAccount') }}</h2>
      <el-form @submit.prevent="handleRegister">
        <el-form-item>
          <el-input v-model="form.username" :placeholder="t('auth.username')" prefix-icon="User" size="large" />
        </el-form-item>
        <el-form-item>
          <el-input v-model="form.email" type="email" :placeholder="t('auth.email')" prefix-icon="Message" size="large" />
        </el-form-item>
        <el-form-item>
          <el-input v-model="form.password" type="password" :placeholder="t('auth.password')" prefix-icon="Lock" size="large" show-password />
        </el-form-item>
        <el-form-item>
          <el-input v-model="form.confirmPassword" type="password" :placeholder="t('auth.confirmPassword')" prefix-icon="Lock" size="large" show-password @keyup.enter="handleRegister" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="large" style="width: 100%" :loading="loading" @click="handleRegister">{{ t('auth.register') }}</el-button>
        </el-form-item>
      </el-form>
      <div style="text-align: center">
        <span style="color: #999">{{ t('auth.hasAccount') }} </span>
        <el-link type="primary" @click="router.push('/login')">{{ t('auth.login') }}</el-link>
      </div>
    </el-card>
  </div>
</template>
