<script setup>
import { ref, onMounted } from 'vue'

const appointments = ref([])
const loading = ref(false)
const saving = ref(false)

const error = ref('')
const message = ref('')

const editingId = ref(null)
const newDate = ref('')
const newTime = ref('')

const token = localStorage.getItem('token')

const timeSlots = [
  '09:00',
  '10:00',
  '11:00',
  '12:00',
  '13:00',
  '14:00',
  '15:00',
  '16:00'
]

const today = new Date()

const minDate =
  today.getFullYear() + '-' +
  String(today.getMonth() + 1).padStart(2, '0') + '-' +
  String(today.getDate()).padStart(2, '0')

// Load appointments
async function loadAppointments() {
  if (!token) {
    return
  }

  loading.value = true
  error.value = ''

  try {
    const response = await fetch(
      'http://localhost:5064/api/appointments',
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )

    if (!response.ok) {
      throw new Error('Failed to load appointments')
    }

    appointments.value = await response.json()

  } catch (err) {
    error.value = 'Could not load your appointments.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

// Format date
function formatDate(date) {
  return new Date(date).toLocaleString('en-GB')
}

// Cancel appointment
async function cancelAppointment(id) {
  const confirmed = confirm(
    'Are you sure you want to cancel this appointment?'
  )

  if (!confirmed) {
    return
  }

  error.value = ''
  message.value = ''
  saving.value = true

  try {
    const response = await fetch(
      `http://localhost:5064/api/appointments/${id}`,
      {
        method: 'DELETE',
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    )

    if (!response.ok) {
      throw new Error('Failed to cancel appointment')
    }

    message.value = 'Appointment cancelled successfully.'

    await loadAppointments()

  } catch (err) {
    error.value = 'Could not cancel appointment.'
    console.error(err)
  } finally {
    saving.value = false
  }
}

// Open reschedule form
function startReschedule(appointment) {
  editingId.value = appointment.id
  newDate.value = appointment.appointmentDate.slice(0, 10)
  newTime.value = appointment.appointmentDate.slice(11, 16)

  error.value = ''
  message.value = ''
}

// Close reschedule form
function cancelReschedule() {
  editingId.value = null
}

// Save new appointment date and time
async function saveReschedule(appointment) {
  error.value = ''
  message.value = ''

  if (!newDate.value || !newTime.value) {
    error.value = 'Please select a date and time.'
    return
  }

  const appointmentDate = `${newDate.value}T${newTime.value}:00`
  const selectedDate = new Date(appointmentDate)

  if (selectedDate.getDay() === 0 || selectedDate.getDay() === 6) {
    error.value = 'Appointments are not available on weekends.'
    return
  }

  if (selectedDate <= new Date()) {
    error.value = 'Please select a future date and time.'
    return
  }

  saving.value = true

  try {
    const response = await fetch(
      `http://localhost:5064/api/appointments/${appointment.id}`,
      {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({
          doctorId: appointment.doctorId,
          appointmentDate: appointmentDate,
          reason: appointment.reason
        })
      }
    )

    if (!response.ok) {
      const data = await response.json().catch(() => ({}))

      throw new Error(
        data.message || 'Failed to reschedule appointment.'
      )
    }

    message.value = 'Appointment rescheduled successfully.'
    editingId.value = null

    await loadAppointments()

  } catch (err) {
    error.value = err.message
    console.error(err)
  } finally {
    saving.value = false
  }
}

onMounted(loadAppointments)
</script>

<template>
  <main class="appointments-page">
    <h1>My Appointments</h1>

    <p class="subtitle">
      View, reschedule or cancel your appointments.
    </p>

    <div v-if="!token" class="message">
      <p>Please log in to view your appointments.</p>

      <RouterLink to="/login" class="button">
        Login
      </RouterLink>
    </div>

    <div v-else>
      <p v-if="loading">
        Loading appointments...
      </p>

      <p v-if="error" class="error">
        {{ error }}
      </p>

      <p v-if="message" class="success">
        {{ message }}
      </p>

      <div
        v-if="!loading && !error && appointments.length === 0"
        class="message"
      >
        <p>You have no appointments yet.</p>

        <RouterLink to="/appointments" class="button">
          Book an Appointment
        </RouterLink>
      </div>

      <div
        v-for="appointment in appointments"
        :key="appointment.id"
        class="appointment-card"
      >
        <h2>
          <template v-if="appointment.doctor">
            Dr. {{ appointment.doctor.firstName }}
            {{ appointment.doctor.lastName }}
          </template>

          <template v-else>
            Doctor #{{ appointment.doctorId }}
          </template>
        </h2>

        <p>
          <strong>Date:</strong>
          {{ formatDate(appointment.appointmentDate) }}
        </p>

        <p>
          <strong>Reason:</strong>
          {{ appointment.reason || 'Not specified' }}
        </p>

        <div class="actions">
          <button
            class="edit-button"
            :disabled="saving"
            @click="startReschedule(appointment)"
          >
            Reschedule
          </button>

          <button
            class="delete-button"
            :disabled="saving"
            @click="cancelAppointment(appointment.id)"
          >
            Cancel Appointment
          </button>
        </div>

        <div
          v-if="editingId === appointment.id"
          class="reschedule-form"
        >
          <h3>Choose New Date and Time</h3>

          <label>
            New Date
            <input
              v-model="newDate"
              type="date"
              :min="minDate"
              required
            />
          </label>

          <label>
            New Time
            <select v-model="newTime">
              <option
                v-for="time in timeSlots"
                :key="time"
                :value="time"
              >
                {{ time }}
              </option>
            </select>
          </label>

          <p class="hint">
            Monday - Friday, 09:00 - 16:00
          </p>

          <div class="actions">
            <button
              class="save-button"
              :disabled="saving"
              @click="saveReschedule(appointment)"
            >
              {{ saving ? 'Saving...' : 'Save Changes' }}
            </button>

            <button
              class="back-button"
              :disabled="saving"
              @click="cancelReschedule"
            >
              Back
            </button>
          </div>
        </div>
      </div>
    </div>
  </main>
</template>

<style scoped>
.appointments-page {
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

.appointment-card {
  background: white;
  padding: 25px;
  margin-bottom: 20px;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
}

.appointment-card h2 {
  color: #163b65;
  margin-top: 0;
}

.appointment-card p {
  color: #526579;
}

.actions {
  display: flex;
  gap: 12px;
  margin-top: 20px;
  flex-wrap: wrap;
}

button,
.button {
  padding: 12px 20px;
  border: none;
  border-radius: 8px;
  color: white;
  cursor: pointer;
  font: inherit;
}

button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.edit-button,
.button,
.save-button {
  background: #2476bd;
}

.delete-button {
  background: #c62828;
}

.back-button {
  background: #6e7c8d;
}

button:hover:not(:disabled) {
  opacity: 0.85;
}

.reschedule-form {
  margin-top: 25px;
  padding: 20px;
  background: #eaf4ff;
  border-radius: 10px;
}

.reschedule-form h3 {
  color: #163b65;
}

label {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-top: 15px;
  color: #163b65;
}

input,
select {
  padding: 12px;
  border: 1px solid #dbe5ef;
  border-radius: 8px;
  background: white;
  font: inherit;
}

.message {
  background: white;
  padding: 30px;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
  text-align: center;
}

.button {
  display: inline-block;
  margin-top: 15px;
  text-decoration: none;
}

.error {
  color: #c62828;
}

.success {
  color: #2e7d32;
}

.hint {
  font-size: 13px;
  color: #526579;
}
</style>
