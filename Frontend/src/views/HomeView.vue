<template>
  <main class="home">
    <section class="hero">
      <h1>Welcome to HospitalSystem</h1>

      <p class="subtitle">
        Your health, our priority.
      </p>

      <p>
        HospitalSystem helps patients find doctors,
        book medical appointments and access
        their health records online.
      </p>

      <div class="buttons">
        <RouterLink to="/appointments" class="primary-button">
          Book an Appointment
        </RouterLink>

        <RouterLink to="/services" class="secondary-button">
          Explore Services
        </RouterLink>
      </div>
    </section>

    <section class="about">
      <h2>About Our Hospital</h2>

      <p>
        We provide medical care in different departments.
        Our goal is to make healthcare more accessible
        and appointment booking easier for patients.
      </p>
    </section>

    <section class="features">
      <h2>Why Choose HospitalSystem?</h2>

      <div class="cards">
        <div class="card">
          <h3>Qualified Doctors</h3>

          <p>
            Find doctors from different medical departments.
          </p>
        </div>

        <div class="card">
          <h3>Easy Appointments</h3>

          <p>
            Choose a doctor, date and preferred appointment time.
          </p>
        </div>

        <div class="card">
          <h3>Online Access</h3>

          <p>
            Manage your appointments and access your
            medical information online.
          </p>
        </div>
      </div>
    </section>
  </main>
</template>

<style scoped>
.home {
  width: 100%;
  max-width: 1100px;
  margin: 0 auto;
  padding: 30px 24px;
}

.hero {
  padding: 65px 30px;
  background: #eaf4ff;
  border-radius: 12px;
  text-align: center;
}

.hero h1 {
  color: #163b65;
  font-size: 36px;
}

.hero p {
  color: #526579;
  line-height: 1.7;
  max-width: 650px;
  margin: 15px auto;
}

.subtitle {
  font-size: 20px;
  font-weight: 600;
}

.buttons {
  display: flex;
  justify-content: center;
  gap: 15px;
  flex-wrap: wrap;
  margin-top: 30px;
}

.primary-button,
.secondary-button {
  display: inline-block;
  padding: 13px 25px;
  border-radius: 8px;
  text-decoration: none;
  font-weight: 600;
}

.primary-button {
  background: #2476bd;
  color: white;
}

.secondary-button {
  background: white;
  color: #2476bd;
  border: 1px solid #2476bd;
}

.primary-button:hover {
  background: #185a94;
}

.secondary-button:hover {
  background: #f0f7ff;
}

.about,
.features {
  margin-top: 50px;
}

.about h2,
.features h2 {
  color: #163b65;
}

.about p {
  color: #526579;
  line-height: 1.7;
}

.cards {
  display: grid;
  grid-template-columns: repeat(
    auto-fit,
    minmax(230px, 1fr)
  );
  gap: 20px;
  margin-top: 25px;
}

.card {
  padding: 25px;
  background: white;
  border: 1px solid #dbe5ef;
  border-radius: 12px;
}

.card h3 {
  color: #163b65;
}

.card p {
  color: #526579;
  line-height: 1.6;
}
</style>
