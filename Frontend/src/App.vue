<script setup>
import { ref } from 'vue'
import { RouterLink, RouterView } from 'vue-router'

const isLoggedIn = ref(!!localStorage.getItem('token'))

function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('email')
  localStorage.removeItem('roles')
  localStorage.removeItem('patientId')

  window.location.href = '/'
}
</script>

<template>
  <div class="app-shell">
    <header class="site-header">
      <div class="header-inner">
        <RouterLink to="/" class="brand">
          ✚ HospitalSystem
        </RouterLink>

        <nav class="site-nav">
          <RouterLink to="/">Home</RouterLink>

          <RouterLink to="/services">Services</RouterLink>

          <RouterLink to="/appointments">
            Book Appointment
          </RouterLink>

          <template v-if="isLoggedIn">
            <RouterLink to="/my-appointments">
              My Appointments
            </RouterLink>

            <RouterLink to="/health-records">
              Health Records
            </RouterLink>

            <button class="logout-button" @click="logout">
              Logout
            </button>
          </template>

          <template v-else>
            <RouterLink to="/login">Login</RouterLink>
            <RouterLink to="/register">Register</RouterLink>
          </template>
        </nav>
      </div>
    </header>

    <RouterView />

    <footer class="site-footer">
      © 2026 HospitalSystem. Student Project.
    </footer>
  </div>
</template>

<style scoped>
.logout-button {
  background: none;
  border: none;
  color: #233b53;
  cursor: pointer;
  font: inherit;
  padding: 0;
}

.logout-button:hover {
  color: #2476bd;
}
</style>
