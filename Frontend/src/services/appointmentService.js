export async function bookAppointment(doctorId, date, time, reason) {
  const token = localStorage.getItem('token')

  if (!token) {
    throw new Error('Please log in first.')
  }

  const appointmentDate = `${date}T${time}:00`

  const response = await fetch(
    'http://localhost:5064/api/appointments',
    {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Authorization: `Bearer ${token}`
      },
      body: JSON.stringify({
        doctorId,
        appointmentDate,
        reason
      })
    }
  )

  if (!response.ok) {
    const data = await response.json().catch(() => ({}))

    if (response.status === 401) {
      throw new Error('Your session has expired. Please log in again.')
    }

    throw new Error(data.message || 'Failed to book appointment.')
  }

  return await response.json()
}
