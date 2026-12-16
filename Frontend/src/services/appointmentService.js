export async function bookAppointment(doctorId, date, time, reason) {
  const token = localStorage.getItem('token')

  if (!token) {
    throw new Error('Please log in first')
  }

  const appointmentDate = `${date}T${time}:00`

  const response = await fetch('http://localhost:5064/api/appointments', {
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
  })

  if (!response.ok) {
    throw new Error('Failed to book appointment')
  }

  return await response.json()
}
