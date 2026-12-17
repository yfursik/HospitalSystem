<script setup>
import { ref, computed, onMounted } from 'vue'
import { getDoctors } from '../services/doctorService.js'
import { bookAppointment } from '../services/appointmentService.js'

const doctors = ref([])
const departments = ref([])

const selectedDepartment = ref('')
const selectedDoctor = ref('')
const appointmentDate = ref('')
const appointmentTime = ref('')
const reason = ref('')

const loading = ref(true)
const saving = ref(false)

const loadError = ref('')
const bookingError = ref('')
const success = ref('')

// Hospital working hours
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

// Today's date
const today = new Date()

const minDate =
  today.getFullYear() + '-' +
  String(today.getMonth() + 1).padStart(2, '0') + '-' +
  String(today.getDate()).padStart(2, '0')

// Load doctors and departments
async function loadData() {
  try {
    doctors.value = await getDoctors()

    const response = await fetch(
      'http://localhost:5064/api/departments'
    )

    if (!response.ok) {
      throw new Error('Failed to load departments')
    }

    departments.value = await response.json()

  } catch (err) {
    loadError.value = 'Could not load hospital data.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

// Filter doctors by department
const filteredDoctors = computed(() => {
  if (!selectedDepartment.value) {
    return doctors.value
  }

  return doctors.value.filter(doctor =>
    doctor.departmentId === selectedDepartment.value
  )
})

// Find selected doctor
const doctorName = computed(() => {
  const doctor = doctors.value.find(
    doctor => doctor.id === selectedDoctor.value
  )

  if (!doctor) {
    return ''
  }

  return `Dr. ${doctor.firstName} ${doctor.lastName}`
})

// Check weekends
const isWeekend = computed(() => {
  if (!appointmentDate.value) {
    return false
  }

  const date = new Date(appointmentDate.value + 'T12:00:00')
  const day = date.getDay()

  return day === 0 || day === 6
})

// Show only future appointment times
const availableTimes = computed(() => {
  if (!appointmentDate.value || isWeekend.value) {
    return []
  }

  return timeSlots.filter(time => {
    const dateTime = new Date(
      appointmentDate.value + 'T' + time + ':00'
    )

    return dateTime > new Date()
  })
})

// Reset time when date changes
function changeDate() {
  appointmentTime.value = ''
  bookingError.value = ''
  success.value = ''
}

// Check booking form
const canBook = computed(() => {
  return (
    selectedDoctor.value &&
    appointmentDate.value &&
    appointmentTime.value &&
    availableTimes.value.includes(appointmentTime.value) &&
    reason.value.trim()
  )
})

// Send appointment to backend
async function submitAppointment() {
  bookingError.value = ''
  success.value = ''

  const token = localStorage.getItem('token')

  if (!token) {
    bookingError.value = 'Please log in before booking.'
    return
  }

  if (!canBook.value) {
    bookingError.value = 'Please complete all fields.'
    return
  }

  saving.value = true

  try {
    await bookAppointment(
      selectedDoctor.value,
      appointmentDate.value,
      appointmentTime.value,
      reason.value.trim()
    )

    success.value = 'Appointment booked successfully!'

    appointmentDate.value = ''
    appointmentTime.value = ''
    reason.value = ''

  } catch (err) {
    bookingError.value = err.message || 'Booking failed.'
    console.error(err)
  } finally {
    saving.value = false
  }
}

onMounted(loadData)
</script>

<template>
  <main class="appointments-page">

    <h1>Book an Appointment</h1>

    <p class="subtitle">
      Select your doctor and preferred appointment time.
    </p>

    <p v-if="loading">
      Loading doctors...
    </p>

    <p v-if="loadError" class="error">
      {{ loadError }}
    </p>

    <form
      v-if="!loading && !loadError"
      class="booking-form"
      @submit.prevent="submitAppointment"
    >

      <label>
        Department

        <select
          v-model="selectedDepartment"
          @change="selectedDoctor = ''"
        >
          <option value="">
            All Departments
          </option>

          <option
            v-for="department in departments"
            :key="department.id"
            :value="department.id"
          >
            {{ department.name }}
          </option>
        </select>
      </label>

      <label>
        Choose a Doctor

        <select v-model="selectedDoctor" required>
          <option value="">
            Select a doctor
          </option>

          <option
            v-for="doctor in filteredDoctors"
            :key="doctor.id"
            :value="doctor.id"
          >
            Dr. {{ doctor.firstName }} {{ doctor.lastName }}
          </option>
        </select>
      </label>

      <label>
        Appointment Date

        <input
          v-model="appointmentDate"
          type="date"
          :min="minDate"
          @change="changeDate"
          required
        />
      </label>

      <p v-if="isWeekend" class="error">
        The hospital is closed on weekends.
        Please choose a weekday.
      </p>

      <label>
        Appointment Time

        <select
          v-model="appointmentTime"
          :disabled="!appointmentDate || isWeekend"
          required
        >
          <option value="">
            Select a time
          </option>

          <option
            v-for="time in availableTimes"
            :key="time"
            :value="time"
          >
            {{ time }}
          </option>
        </select>
      </label>

      <p class="working-hours">
        Working hours: Monday - Friday, 09:00 - 17:00
      </p>

      <p
        v-if="appointmentDate && !isWeekend && availableTimes.length === 0"
        class="error"
      >
        No appointment times available for this date.
      </p>

      <label>
        Reason for Visit

        <textarea
          v-model="reason"
          placeholder="Describe the reason for your visit"
          rows="3"
          maxlength="255"
          required
        ></textarea>
      </label>

      <div v-if="canBook" class="booking-preview">
        <h2>Appointment Preview</h2>

        <p><strong>Doctor:</strong> {{ doctorName }}</p>
        <p><strong>Date:</strong> {{ appointmentDate }}</p>
        <p><strong>Time:</strong> {{ appointmentTime }}</p>
        <p><strong>Reason:</strong> {{ reason }}</p>
      </div>

      <p v-if="bookingError" class="error">
        {{ bookingError }}
      </p>

      <p v-if="success" class="success">
        {{ success }}
      </p>

      <button
        type="submit"
        class="book-button"
        :disabled="!canBook || saving"
      >
        {{ saving ? 'Booking...' : 'Book Appointment' }}
      </button>

    </form>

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

.booking-form {
  background: white;
  padding: 30px;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
}

label {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin-bottom: 20px;
  font-weight: 600;
  color: #163b65;
}

select,
input,
textarea {
  width: 100%;
  padding: 12px;
  border: 1px solid #dbe5ef;
  border-radius: 8px;
  background: white;
  font: inherit;
  color: #233b53;
}

select:disabled {
  background: #f0f0f0;
}

.working-hours {
  color: #2476bd;
  font-size: 14px;
  margin-bottom: 25px;
}

.booking-preview {
  margin: 25px 0;
  padding: 20px;
  background: #eaf4ff;
  border-radius: 10px;
}

.booking-preview h2 {
  color: #163b65;
}

.booking-preview p {
  color: #526579;
}

.book-button {
  width: 100%;
  padding: 14px;
  margin-top: 15px;
  background: #2476bd;
  color: white;
  border: none;
  border-radius: 8px;
  font: inherit;
  font-weight: 600;
  cursor: pointer;
}

.book-button:hover {
  background: #185a94;
}

.book-button:disabled {
  background: #a9bfce;
  cursor: not-allowed;
}

.error {
  color: #c62828;
  font-size: 14px;
}

.success {
  color: #2e7d32;
  font-weight: 600;
}
</style>
