// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(() => {
	const bookingModal = document.getElementById("bookingModal");

	if (!bookingModal || typeof bootstrap === "undefined") {
		return;
	}

	const modal = bootstrap.Modal.getOrCreateInstance(bookingModal);
	const carImage = document.getElementById("bookingCarImage");
	const carTitle = document.getElementById("bookingCarTitle");
	const carMeta = document.getElementById("bookingCarMeta");
	const carFeatures = document.getElementById("bookingCarFeatures");
	const carPrice = document.getElementById("bookingCarPrice");
	const carIdInput = document.getElementById("bookingCarId");
	const startDateInput = document.getElementById("bookingStartDate");
	const endDateInput = document.getElementById("bookingEndDate");
	const startDateDisplayInput = document.getElementById("bookingStartDateDisplay");
	const endDateDisplayInput = document.getElementById("bookingEndDateDisplay");
	const dailyRateLabel = document.getElementById("bookingDailyRate");
	const numberOfDaysLabel = document.getElementById("bookingNumberOfDays");
	const totalPriceLabel = document.getElementById("bookingTotalPrice");
	const bookingForm = document.getElementById("bookingForm");

	let activeDailyRate = 0;

	const toIsoDateValue = (date) => {
		const year = date.getFullYear();
		const month = String(date.getMonth() + 1).padStart(2, "0");
		const day = String(date.getDate()).padStart(2, "0");
		return `${year}-${month}-${day}`;
	};

	const toDisplayDateValue = (date) => {
		const month = String(date.getMonth() + 1).padStart(2, "0");
		const day = String(date.getDate()).padStart(2, "0");
		const year = date.getFullYear();
		return `${month}/${day}/${year}`;
	};

	const parseDisplayDate = (value) => {
		if (!value) {
			return null;
		}

		const cleanedValue = value.trim();
		const parts = cleanedValue.split(/[\/\-\.]/).map((part) => part.trim());

		if (parts.length !== 3) {
			return null;
		}

		const [firstPart, secondPart, thirdPart] = parts.map(Number);
		if ([firstPart, secondPart, thirdPart].some((part) => Number.isNaN(part))) {
			return null;
		}

		let month = firstPart;
		let day = secondPart;
		let year = thirdPart;

		if (firstPart > 12 && secondPart <= 12) {
			day = firstPart;
			month = secondPart;
		}

		if (year < 100) {
			year += 2000;
		}

		const date = new Date(year, month - 1, day);
		if (Number.isNaN(date.getTime())) {
			return null;
		}

		if (date.getMonth() !== month - 1 || date.getDate() !== day || date.getFullYear() !== year) {
			return null;
		}

		return date;
	};

	const parseIsoDate = (value) => {
		if (!value) {
			return null;
		}

		const date = new Date(`${value}T00:00:00`);
		return Number.isNaN(date.getTime()) ? null : date;
	};

	const formatMoney = (amount) => `$${Math.round(amount).toLocaleString("en-US")}`;

	const syncTotals = () => {
		const startDate = parseDisplayDate(startDateDisplayInput.value);
		const endDate = parseDisplayDate(endDateDisplayInput.value);

		if (!startDate || !endDate) {
			dailyRateLabel.textContent = formatMoney(activeDailyRate);
			numberOfDaysLabel.textContent = "1";
			totalPriceLabel.textContent = formatMoney(activeDailyRate);
			startDateInput.value = "";
			endDateInput.value = "";
			return;
		}

		if (endDate < startDate) {
			endDateDisplayInput.value = startDateDisplayInput.value;
		}

		const correctedEndDate = parseDisplayDate(endDateDisplayInput.value);
		const numberOfDays = Math.max(1, Math.floor((correctedEndDate - startDate) / 86400000) + 1);
		const totalPrice = numberOfDays * activeDailyRate;
		startDateInput.value = toIsoDateValue(startDate);
		endDateInput.value = toIsoDateValue(correctedEndDate);

		dailyRateLabel.textContent = formatMoney(activeDailyRate);
		numberOfDaysLabel.textContent = String(numberOfDays);
		totalPriceLabel.textContent = formatMoney(totalPrice);
	};

	const applyDefaultDates = () => {
		const today = new Date();
		const tomorrow = new Date(today);
		tomorrow.setDate(today.getDate() + 1);

		startDateDisplayInput.value = toDisplayDateValue(today);
		endDateDisplayInput.value = toDisplayDateValue(tomorrow);
		startDateInput.value = toIsoDateValue(today);
		endDateInput.value = toIsoDateValue(tomorrow);
		syncTotals();
	};

	document.querySelectorAll("[data-booking-trigger]").forEach((button) => {
		button.addEventListener("click", () => {
			const dataset = button.dataset;
			activeDailyRate = Number(dataset.carPrice || 0);

			carImage.src = dataset.carImage || "";
			carImage.alt = dataset.carTitle || "Selected car";
			carTitle.textContent = dataset.carTitle || "Car";
			carMeta.textContent = `${dataset.carYear || ""} • ${String(dataset.carType || "").toLowerCase()}`;
			carPrice.textContent = formatMoney(activeDailyRate);
			carIdInput.value = dataset.carId || "";

			carFeatures.innerHTML = "";
			(dataset.carFeatures || "")
				.split("||")
				.map((item) => item.trim())
				.filter(Boolean)
				.forEach((feature) => {
					const badge = document.createElement("span");
					badge.textContent = feature;
					carFeatures.appendChild(badge);
				});

			applyDefaultDates();
			modal.show();
		});
	});

	startDateDisplayInput.addEventListener("change", () => {
		const startDate = parseDisplayDate(startDateDisplayInput.value);
		if (startDate) {
			if (!endDateDisplayInput.value || parseDisplayDate(endDateDisplayInput.value) < startDate) {
				endDateDisplayInput.value = toDisplayDateValue(startDate);
			}
		}

		syncTotals();
	});

	endDateDisplayInput.addEventListener("change", syncTotals);

	bookingForm.addEventListener("submit", (event) => {
		const startDate = parseDisplayDate(startDateDisplayInput.value);
		const endDate = parseDisplayDate(endDateDisplayInput.value);

		if (!startDate || !endDate) {
			event.preventDefault();
			return;
		}

		startDateInput.value = toIsoDateValue(startDate);
		endDateInput.value = toIsoDateValue(endDate);
		syncTotals();
	});
})();
