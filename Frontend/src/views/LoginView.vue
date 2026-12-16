<script setup>
import { ref } from 'vue'

const email = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function login() {
  error.value = ''
  loading.value = true

  try {
    const response = await fetch('http://localhost:5064/api/auth/login', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        email: email.value,
        password: password.value
      })
    })

    const data = await response.json()

    if (!response.ok) {
      error.value = data.message || 'Login failed.'
      return
    }

    localStorage.setItem('token', data.token)
    localStorage.setItem('email', data.email)
    localStorage.setItem('roles', JSON.stringify(data.roles))

    // Save the patient ID returned by the backend
    if (data.patientId !== null && data.patientId !== undefined) {
      localStorage.setItem('patientId', String(data.patientId))
    } else {
      localStorage.removeItem('patientId')
    }

    window.location.href = '/appointments'

  } catch (err) {
    error.value = 'Cannot connect to the server.'
    console.error(err)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="auth-page">
    <div class="auth-card">
      <h1>Login</h1>

      <p>Sign in to your HospitalSystem account.</p>

      <form @submit.prevent="login">
        <label>
          Email
          <input
            v-model="email"
            type="email"
            placeholder="Enter your email"
            required
          />
        </label>

        <label>
          Password
          <input
            v-model="password"
            type="password"
            placeholder="Enter your password"
            required
          />
        </label>

        <p v-if="error" class="error">
          {{ error }}
        </p>

        <button type="submit" :disabled="loading">
          {{ loading ? 'Signing in...' : 'Login' }}
        </button>
      </form>

      <p class="link-text">
        Don't have an account?
        <RouterLink to="/register">Register here</RouterLink>
      </p>
    </div>
  </main>
</template>

<style scoped>
.auth-page {
  display: flex;
  justify-content: center;
  padding: 60px 20px;
}

.auth-card {
  width: 100%;
  max-width: 420px;
  padding: 35px;
  background: white;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
}

h1 {
  color: #163b65;
}

p {
  color: #526579;
}

label {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-top: 20px;
  font-weight: 600;
  color: #163b65;
}

input {
  padding: 12px;
  border: 1px solid #dbe5ef;
  border-radius: 8px;
  font: inherit;
}

button {
  width: 100%;
  margin-top: 25px;
  padding: 12px;
  background: #2476bd;
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
}

button:hover {
  background: #185a94;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.error {
  color: #c62828;
}

.link-text {
  margin-top: 20px;
  text-align: center;
}

a {
  color: #2476bd;
}
</style>
