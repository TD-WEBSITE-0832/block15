// ============================================
// MODAL FUNCTIONALITY - SIGN IN & SIGN UP
// ============================================

const signInBtn = document.querySelector('.glass-btn-primary');
const signUpBtn = document.querySelector('.glass-btn-secondary');
const signInModal = document.getElementById('signInModal');
const signUpModal = document.getElementById('signUpModal');

function openModal(modal) {
    if (modal) {
        modal.classList.add('active');
        document.body.style.overflow = 'hidden';
    }
}

function closeModal(modal) {
    if (modal) {
        modal.classList.remove('active');
        document.body.style.overflow = 'auto';
    }
}

// Open modals on button click
signInBtn?.addEventListener('click', () => openModal(signInModal));
signUpBtn?.addEventListener('click', () => openModal(signUpModal));

// Close modal on X button click
document.querySelectorAll('.modal-close').forEach(btn => {
    btn.addEventListener('click', (e) => {
        closeModal(e.target.closest('.modal'));
    });
});

// Close modal on overlay click
document.querySelectorAll('.modal').forEach(modal => {
    modal.addEventListener('click', (e) => {
        if (e.target === modal) {
            closeModal(modal);
        }
    });
});

// Switch between Sign In and Sign Up
document.querySelectorAll('.switch-modal').forEach(btn => {
    btn.addEventListener('click', (e) => {
        e.preventDefault();
        const targetModalId = btn.getAttribute('data-modal');
        const targetModal = document.getElementById(targetModalId);
        const currentModal = btn.closest('.modal');
        
        closeModal(currentModal);
        setTimeout(() => openModal(targetModal), 100);
    });
});

// Handle form submissions
document.querySelectorAll('.modal-form').forEach(form => {
    form.addEventListener('submit', (e) => {
        e.preventDefault();
        // Show success message or redirect
        alert('✅ Success! Form submitted.');
        closeModal(form.closest('.modal'));
    });
});

// ============================================
// SMOOTH SCROLL ANIMATION
// ============================================

document.querySelectorAll('.glass-nav').forEach(link => {
    link.addEventListener('click', function(e) {
        const href = this.getAttribute('href');
        
        if (href.startsWith('#')) {
            e.preventDefault();
            const target = document.querySelector(href);
            
            if (target) {
                // Add animation class
                target.classList.remove('scroll-animate');
                // Trigger reflow to restart animation
                void target.offsetWidth;
                target.classList.add('scroll-animate');
                
                // Smooth scroll
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        }
    });
});

// ============================================
// SCROLL REVEAL ANIMATION
// ============================================

const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -100px 0px'
};

const observer = new IntersectionObserver(function(entries) {
    entries.forEach(entry => {
        if (entry.isIntersecting && !entry.target.classList.contains('scroll-animate')) {
            entry.target.classList.add('scroll-animate');
        }
    });
}, observerOptions);

// Observe sections
document.querySelectorAll('#features, #about, #testimonials, #help').forEach(section => {
    observer.observe(section);
});

// ============================================
// NAVIGATION SCROLL EFFECT
// ============================================

window.addEventListener("scroll", function () {
    const nav = document.querySelector(".block1");

    if (window.scrollY > 10) {
        nav.classList.add("active");
    } else {
        nav.classList.remove("active");
    }
});

// ============================================
// TESTIMONIALS SLIDER
// ============================================

class TestimonialsSlider {
    constructor() {
        this.currentIndex = 0;
        this.cards = document.querySelectorAll(".card12");
        this.indicators = document.querySelectorAll(".left-indicators span");
        this.prevBtn = document.querySelector(".bt4.left");
        this.nextBtn = document.querySelector(".bt4.right");
        this.autoPlayInterval = null;
        
        this.init();
    }

    init() {
        if (this.cards.length === 0) return;

        // Set first indicator as active
        this.updateIndicators();

        // Add event listeners to buttons
        if (this.prevBtn) this.prevBtn.addEventListener("click", () => this.prev());
        if (this.nextBtn) this.nextBtn.addEventListener("click", () => this.next());

        // Add click event to indicators
        this.indicators.forEach((indicator, index) => {
            indicator.addEventListener("click", () => this.goToSlide(index));
        });

        // Start auto-play
        this.startAutoPlay();

        // Pause on hover
        const sliderContainer = document.querySelector(".block8");
        if (sliderContainer) {
            sliderContainer.addEventListener("mouseenter", () => this.stopAutoPlay());
            sliderContainer.addEventListener("mouseleave", () => this.startAutoPlay());
        }
    }

    updateIndicators() {
        this.indicators.forEach((indicator, index) => {
            if (index === this.currentIndex) {
                indicator.classList.add("active");
            } else {
                indicator.classList.remove("active");
            }
        });
    }

    moveSlider() {
        const container = document.querySelector(".block8");
        if (!container) return;

        const cardWidth = this.cards[0].offsetWidth;
        const gap = 30;
        const totalWidth = (cardWidth + gap) * this.currentIndex;

        container.style.transform = `translateX(-${totalWidth}px)`;
        container.style.transition = "transform 0.4s cubic-bezier(0.34, 1.56, 0.64, 1)";

        this.updateIndicators();
    }

    next() {
        this.currentIndex++;
        if (this.currentIndex >= this.cards.length) {
            this.currentIndex = 0;
        }
        this.moveSlider();
    }

    prev() {
        this.currentIndex--;
        if (this.currentIndex < 0) {
            this.currentIndex = this.cards.length - 1;
        }
        this.moveSlider();
    }

    goToSlide(index) {
        this.currentIndex = index;
        this.moveSlider();
    }

    startAutoPlay() {
        this.autoPlayInterval = setInterval(() => {
            this.next();
        }, 5000); // Har 5 sekundda o'zgaradi
    }

    stopAutoPlay() {
        clearInterval(this.autoPlayInterval);
    }
}

// Initialize slider when DOM is ready
document.addEventListener("DOMContentLoaded", function () {
    new TestimonialsSlider();
});

// Fallback for older browsers
if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", function () {
        new TestimonialsSlider();
    });
} else {
    new TestimonialsSlider();
}