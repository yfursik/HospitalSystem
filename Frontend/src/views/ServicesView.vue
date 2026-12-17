<script setup>
import { ref, onMounted } from 'vue'

const departments = ref([])
const doctors = ref([])

const loading = ref(true)
const error = ref('')

async function loadServices() {
  try {
    const departmentsResponse = await fetch(
      'http://localhost:5064/api/departments'
    )

    const doctorsResponse = await fetch(
      'http://localhost:5064/api/doctors'
    )

    if (!departmentsResponse.ok || !doctorsResponse.ok) {
      throw new Error('Failed to load hospital services')
    }

    departments.value = await departmentsResponse.json()
    doctors.value = await doctorsResponse.json()

  } catch (err) {
    error.value = 'Could not load hospital departments.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

function getDoctorsByDepartment(departmentId) {
  return doctors.value.filter(
    doctor => doctor.departmentId === departmentId
  )
}

onMounted(loadServices)
</script>

<template>
  <main class="services-page">
    <h1>Medical Services</h1>

    <p class="subtitle">
      Explore our hospital departments and available doctors.
    </p>

    <p v-if="loading">
      Loading departments...
    </p>

    <p v-if="error" class="error">
      {{ error }}
    </p>

    <div v-if="!loading && !error" class="department-list">
      <div
        v-for="department in departments"
        :key="department.id"
        class="department-card"
      >
        <h2>{{ department.name }}</h2>

        <h3>Available Doctors</h3>

        <div
          v-if="getDoctorsByDepartment(department.id).length === 0"
        >
          <p>No doctors available in this department yet.</p>
        </div>

        <ul v-else>
          <li
            v-for="doctor in getDoctorsByDepartment(department.id)"
            :key="doctor.id"
          >
            <strong>
              Dr. {{ doctor.firstName }} {{ doctor.lastName }}
            </strong>

            <span>
              {{ doctor.specialization }}
            </span>
          </li>
        </ul>

        <RouterLink to="/appointments" class="book-button">
          Book an Appointment
        </RouterLink>
      </div>
    </div>
  </main>
</template>

<style scoped>
.services-page {
  max-width: 1100px;
  margin: 0 auto;
  padding: 50px 24px;
}

h1 {
  color: #163b65;
}

.subtitle {
  color: #526579;
  margin-bottom: 35px;
}

.department-list {
  display: grid;
  grid-template-columns: repeat(
    auto-fit,
    minmax(280px, 1fr)
  );
  gap: 25px;
}

.department-card {
  background: white;
  padding: 30px;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
}

.department-card h2 {
  color: #163b65;
  margin-top: 0;
}

.department-card h3 {
  color: #2476bd;
  font-size: 17px;
  margin-top: 25px;
}

.department-card ul {
  padding-left: 20px;
}

.department-card li {
  margin-bottom: 15px;
  color: #233b53;
}

.department-card li strong {
  display: block;
}

.department-card li span {
  display: block;
  margin-top: 5px;
  color: #6e7c8d;
  font-size: 14px;
}

.book-button {
  display: inline-block;
  margin-top: 20px;
  padding: 12px 20px;
  background: #2476bd;
  color: white;
  border-radius: 8px;
  text-decoration: none;
}

.book-button:hover {
  background: #185a94;
}

.error {
  color: #c62828;
}
</style>
