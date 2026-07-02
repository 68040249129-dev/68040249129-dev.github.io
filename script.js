const squares = document.querySelectorAll('.contribution-square');

if (squares.length) {
  squares.forEach((square) => {
    square.addEventListener('mouseenter', () => {
      const level = Number(square.dataset.count);
      const label = ['No contributions', 'Light', 'Moderate', 'Active', 'Very active'][level] || 'Activity';
      square.setAttribute('aria-label', `${label} contributions`);
    });
  });
}
