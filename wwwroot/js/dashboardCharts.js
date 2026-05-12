window.dashboardCharts = {
    charts: {},

    renderCharts: function (items) {
        if (typeof Chart === "undefined") {
            return;
        }

        if (!items || items.length === 0) {
            return;
        }

        const isDarkTheme = document.body.dataset.dashboardTheme === "dark";
        const textColor = isDarkTheme ? "#e5e7eb" : "#374151";
        const gridColor = isDarkTheme ? "rgba(148, 163, 184, 0.18)" : "rgba(107, 114, 128, 0.18)";

        items.forEach(item => {
            const canvasId = item.canvasId || item.CanvasId;
            const chartType = item.chartType || item.ChartType || "bar";
            const labels = item.labels || item.Labels || [];
            const values = item.values || item.Values || [];

            const canvas = document.getElementById(canvasId);

            if (!canvas) {
                return;
            }

            if (this.charts[canvasId]) {
                this.charts[canvasId].destroy();
            }

            const hasScales = !["pie", "doughnut", "polarArea"].includes(chartType);

            this.charts[canvasId] = new Chart(canvas, {
                type: chartType,
                data: {
                    labels: labels,
                    datasets: [{
                        label: "Данные",
                        data: values
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            labels: {
                                color: textColor
                            }
                        }
                    },
                    scales: hasScales ? {
                        x: {
                            ticks: { color: textColor },
                            grid: { color: gridColor }
                        },
                        y: {
                            ticks: { color: textColor },
                            grid: { color: gridColor }
                        }
                    } : undefined
                }
            });
        });
    },

    destroyCharts: function () {
        Object.keys(this.charts).forEach(key => {
            this.charts[key].destroy();
        });

        this.charts = {};
    }
};
