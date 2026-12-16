<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const firstName = ref('')
const lastName = ref('')
const personalNumber = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')

const error = ref('')
const loading = ref(false)

async function register() {
  error.value = ''

  if (password.value !== confirmPassword.value) {
    error.value = 'Passwords do not match'
    return
  }

  loading.value = true

  try {
    const response = await fetch('http://localhost:5064/api/auth/register', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        firstName: firstName.value,
        lastName: lastName.value,
        personalNumber: personalNumber.value,
        email: email.value,
        password: password.value
      })
    })

    const data = await response.json()

    if (!response.ok) {
      if (Array.isArray(data)) {
        error.value = data.map(item => item.description).join(', ')
      } else {
        error.value = data.message || 'Registration failed'
      }

      return
    }

    await router.push('/login')

  } catch (err) {
    error.value = 'Cannot connect to the server'
    console.error(err)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="auth-page">
    <div class="auth-card">
      <h1>Create Account</h1>
      <p>Register as a new patient.</p>

      <form @submit.prevent="register">

        <label>
          First Name
          <input
            v-model="firstName"
            type="text"
            maxlength="50"
            required
          />
        </label>

        <label>
          Last Name
          <input
            v-model="lastName"
            type="text"
            maxlength="50"
            required
          />
        </label>

        <label>
          Personal Number
          <input
            v-model="personalNumber"
            type="text"
            maxlength="11"
            placeholder="Patient identification number"
            required
          />
        </label>

        <label>
          Email
          <input
            v-model="email"
            type="email"
            required
          />
        </label>

        <label>
          Password
          <input
            v-model="password"
            type="password"
            minlength="6"
            required
          />
        </label>

        <small>
          At least 6 characters and one number.
        </small>

        <label>
          Confirm Password
          <input
            v-model="confirmPassword"
            type="password"
            required
          />
        </label>

        <p v-if="error" class="error">
          {{ error }}
        </p>

        <button type="submit" :disabled="loading">
          {{ loading ? 'Creating account...' : 'Register' }}
        </button>
      </form>

      <p class="link-text">
        Already have an account?
        <RouterLink to="/login">Login here</RouterLink>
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
  color: #163b65;
  font-weight: 600;
}

input {
  padding: 12px;
  border: 1px solid #dbe5ef;
  border-radius: 8px;
  font: inherit;
}

small {
  display: block;
  margin-top: 8px;
  color: #6e7c8d;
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
