<script setup>
import { ref, onMounted } from 'vue'

const records = ref([])
const loading = ref(false)
const error = ref('')

const token = localStorage.getItem('token')
const patientId = localStorage.getItem('patientId')

async function loadRecords() {
  if (!token || !patientId) {
    return
  }

  loading.value = true
  error.value = ''

  try {
    const response = await fetch(
      `http://localhost:5064/api/medicalrecords/patient/${patientId}`,
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )

    if (!response.ok) {
      throw new Error('Failed to load medical records')
    }

    records.value = await response.json()

  } catch (err) {
    error.value = 'Could not load your medical records.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

function formatDate(date) {
  return new Date(date).toLocaleDateString('en-GB')
}

onMounted(loadRecords)
</script>

<template>
  <main class="records-page">
    <h1>My Health Records</h1>

    <p class="subtitle">
      View your medical history and examination results.
    </p>

    <div v-if="!token" class="message">
      <p>Please log in to view your medical records.</p>

      <RouterLink to="/login" class="button">
        Login
      </RouterLink>
    </div>

    <div v-else-if="!patientId" class="message">
      <h2>Patient Profile Not Found</h2>

      <p>
        Please log out and sign in again using a patient account.
      </p>
    </div>

    <div v-else>
      <p v-if="loading">
        Loading medical records...
      </p>

      <p v-if="error" class="error">
        {{ error }}
      </p>

      <div
        v-if="!loading && !error && records.length === 0"
        class="message"
      >
        <h2>No Medical Records</h2>

        <p>
          Your medical history is currently empty.
        </p>
      </div>

      <div
        v-for="record in records"
        :key="record.id"
        class="record-card"
      >
        <h2>Medical Examination</h2>

        <p>
          <strong>Date:</strong>
          {{ formatDate(record.dateCreated) }}
        </p>

        <p>
          <strong>Doctor:</strong>

          <span v-if="record.doctor">
            Dr. {{ record.doctor.firstName }}
            {{ record.doctor.lastName }}
          </span>

          <span v-else>
            Doctor #{{ record.doctorId }}
          </span>
        </p>

        <div class="description">
          <strong>Medical Notes:</strong>

          <p>
            {{ record.description }}
          </p>
        </div>
      </div>
    </div>
  </main>
</template>

<style scoped>
.records-page {
  max-width: 900px;
  margin: 0 auto;
  padding: 50px 24px;
}

h1 {
  color: #163b65;
}

.subtitle {
  color: #526579;
  margin-bottom: 30px;
}

.record-card {
  background: white;
  padding: 25px;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
  margin-bottom: 20px;
}

.record-card h2 {
  color: #163b65;
  margin-top: 0;
}

.record-card p {
  color: #526579;
}

.description {
  margin-top: 20px;
  padding: 20px;
  background: #eaf4ff;
  border-radius: 8px;
}

.description strong {
  color: #163b65;
}

.message {
  background: white;
  padding: 30px;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
  text-align: center;
}

.message h2 {
  color: #163b65;
}

.message p {
  color: #526579;
}

.button {
  display: inline-block;
  margin-top: 15px;
  padding: 12px 24px;
  background: #2476bd;
  color: white;
  border-radius: 8px;
  text-decoration: none;
}

.error {
  color: #c62828;
}
</style>
