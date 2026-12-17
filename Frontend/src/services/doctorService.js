export async function getDoctors() {
  const response = await fetch('http://localhost:5064/api/doctors')

  if (!response.ok) {
    throw new Error('Failed to load doctors')
  }

  return await response.json()
}
