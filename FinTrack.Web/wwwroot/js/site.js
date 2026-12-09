// Grafy Chart.js: monochromatické, data z atributu data-chart-data
(function () {
    'use strict';

    if (typeof Chart === 'undefined') {
        return;
    }

    var INK = '#191C1F';
    var MUTED = '#555B61';
    var BORDER = '#E2E4E6';
    var GRAY = '#B4B9BE';
    var money = new Intl.NumberFormat('cs-CZ', { style: 'currency', currency: 'CZK' });
    var compact = new Intl.NumberFormat('cs-CZ', { maximumFractionDigits: 0 });

    Chart.defaults.font.family = 'Inter, system-ui, sans-serif';
    Chart.defaults.font.size = 12;
    Chart.defaults.color = MUTED;

    var tooltip = {
        backgroundColor: INK,
        titleColor: '#fff',
        bodyColor: '#fff',
        borderColor: '#fff',
        borderWidth: 0,
        cornerRadius: 8,
        padding: 10,
        displayColors: false,
        callbacks: {
            label: function (ctx) {
                return ctx.dataset.label + ': ' + money.format(ctx.parsed.y);
            }
        }
    };

    // Zůstatek v hero kartě: bílá čára na tmavém pozadí
    function heroLine(canvas, data) {
        var values = data.datasets[0].values;
        return new Chart(canvas, {
            type: 'line',
            data: {
                labels: data.labels,
                datasets: [{
                    label: data.datasets[0].label,
                    data: values,
                    borderColor: '#fff',
                    borderWidth: 2,
                    tension: 0,
                    fill: false,
                    pointRadius: values.map(function (_, i) { return i === values.length - 1 ? 4 : 0; }),
                    pointBackgroundColor: '#fff',
                    pointHoverRadius: 4
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                layout: { padding: 6 },
                interaction: { mode: 'index', intersect: false },
                plugins: { legend: { display: false }, tooltip: Object.assign({}, tooltip, { backgroundColor: '#fff', titleColor: INK, bodyColor: INK }) },
                scales: { x: { display: false }, y: { display: false } }
            }
        });
    }

    // Příjmy a výdaje: sloupce ink + šedá
    function cashFlow(canvas, data) {
        var colors = [INK, GRAY];
        return new Chart(canvas, {
            type: 'bar',
            data: {
                labels: data.labels,
                datasets: data.datasets.map(function (ds, i) {
                    return {
                        label: ds.label,
                        data: ds.values,
                        backgroundColor: colors[i % colors.length],
                        borderRadius: 4,
                        maxBarThickness: 24
                    };
                })
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'top',
                        align: 'end',
                        labels: { color: INK, boxWidth: 10, boxHeight: 10, useBorderRadius: true, borderRadius: 5 }
                    },
                    tooltip: tooltip
                },
                scales: {
                    x: { grid: { display: false }, border: { color: BORDER } },
                    y: {
                        border: { display: false },
                        grid: { color: BORDER },
                        ticks: { callback: function (v) { return compact.format(v); } }
                    }
                }
            }
        });
    }

    var builders = { 'hero-line': heroLine, 'cash-flow': cashFlow };

    document.querySelectorAll('canvas[data-chart]').forEach(function (canvas) {
        var build = builders[canvas.dataset.chart];
        if (build) {
            build(canvas, JSON.parse(canvas.dataset.chartData));
        }
    });
})();
