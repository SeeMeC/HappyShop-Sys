<script setup>
import { useI18n } from 'vue-i18n'

const { locale } = useI18n()

const languages = [
  { value: 'zh-TW', label: '繁體中文' },
  { value: 'zh-CN', label: '简体中文' },
  { value: 'en', label: 'English' },
  { value: 'th', label: 'ภาษาไทย' }
]

const changeLanguage = (lang) => {
  locale.value = lang
  localStorage.setItem('locale', lang)
  // Reload to apply Element Plus locale change
  window.location.reload()
}
</script>

<template>
  <el-dropdown @command="changeLanguage" trigger="click">
    <span class="lang-trigger">
      <el-icon><Operation /></el-icon>
      {{ languages.find(l => l.value === locale)?.label }}
      <el-icon class="el-icon--right"><ArrowDown /></el-icon>
    </span>
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item
          v-for="lang in languages"
          :key="lang.value"
          :command="lang.value"
          :class="{ 'is-active': locale === lang.value }"
        >
          {{ lang.label }}
        </el-dropdown-item>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>

<style scoped>
.lang-trigger {
  display: flex;
  align-items: center;
  gap: 4px;
  cursor: pointer;
  color: #606266;
  font-size: 14px;
}
.lang-trigger:hover {
  color: #409eff;
}
:deep(.is-active) {
  color: #409eff;
  font-weight: bold;
}
</style>
