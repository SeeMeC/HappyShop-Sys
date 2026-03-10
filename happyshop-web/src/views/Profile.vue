<script setup>
import { ref, onMounted } from 'vue'
import { useUserStore } from '../stores/user'
import { userApi, authApi } from '../api'
import { ElMessage } from 'element-plus'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const userStore = useUserStore()
const profileForm = ref({ nickname: '', phone: '', avatarUrl: '' })
const passwordForm = ref({ oldPassword: '', newPassword: '', confirmPassword: '' })
const loading = ref(false)
const pwdLoading = ref(false)

onMounted(() => {
  if (userStore.userInfo) {
    profileForm.value = {
      nickname: userStore.userInfo.nickname || '',
      phone: userStore.userInfo.phone || '',
      avatarUrl: userStore.userInfo.avatarUrl || ''
    }
  }
})

async function updateProfile() {
  loading.value = true
  try {
    await userApi.updateProfile(profileForm.value)
    await userStore.fetchProfile()
    ElMessage.success(t('profile.updated'))
  } catch { } finally {
    loading.value = false
  }
}

async function changePassword() {
  if (passwordForm.value.newPassword !== passwordForm.value.confirmPassword) {
    ElMessage.warning(t('auth.passwordMismatch'))
    return
  }
  pwdLoading.value = true
  try {
    await authApi.changePassword({
      oldPassword: passwordForm.value.oldPassword,
      newPassword: passwordForm.value.newPassword
    })
    ElMessage.success(t('profile.passwordChanged'))
    passwordForm.value = { oldPassword: '', newPassword: '', confirmPassword: '' }
  } catch { } finally {
    pwdLoading.value = false
  }
}
</script>

<template>
  <div style="max-width: 600px; margin: 0 auto">
    <el-card>
      <template #header><h3 style="margin: 0">{{ t('profile.title') }}</h3></template>
      <el-form label-width="100px">
        <el-form-item :label="t('auth.username')">
          <el-input :model-value="userStore.userInfo?.username" disabled />
        </el-form-item>
        <el-form-item :label="t('auth.email')">
          <el-input :model-value="userStore.userInfo?.email" disabled />
        </el-form-item>
        <el-form-item :label="t('profile.nickname')">
          <el-input v-model="profileForm.nickname" />
        </el-form-item>
        <el-form-item :label="t('profile.phone')">
          <el-input v-model="profileForm.phone" />
        </el-form-item>
        <el-form-item :label="t('profile.avatarUrl')">
          <el-input v-model="profileForm.avatarUrl" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading" @click="updateProfile">{{ t('common.save') }}</el-button>
        </el-form-item>
      </el-form>
    </el-card>
    <el-card style="margin-top: 20px">
      <template #header><h3 style="margin: 0">{{ t('profile.changePassword') }}</h3></template>
      <el-form label-width="140px">
        <el-form-item :label="t('profile.oldPassword')">
          <el-input v-model="passwordForm.oldPassword" type="password" show-password />
        </el-form-item>
        <el-form-item :label="t('profile.newPassword')">
          <el-input v-model="passwordForm.newPassword" type="password" show-password />
        </el-form-item>
        <el-form-item :label="t('auth.confirmPassword')">
          <el-input v-model="passwordForm.confirmPassword" type="password" show-password />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="pwdLoading" @click="changePassword">{{ t('profile.changePassword') }}</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>
