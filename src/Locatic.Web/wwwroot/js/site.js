const alerts = document.querySelectorAll('.alert')

alerts.forEach(alert => {
  alert.setAttribute('role', 'status')
})
