/**
 * SIMS – site.js
 * Chức năng: client-side table search, grade input validation
 * Không dùng thư viện ngoài (vanilla JS thuần).
 */

// ── Table search / filter ──────────────────────────────────────────────────
/**
 * Gắn chức năng tìm kiếm cho một bảng.
 * @param {string} inputId   ID của ô input tìm kiếm
 * @param {string} tableId   ID của bảng <table>
 * @param {string} countId   ID của span hiển thị số kết quả (tuỳ chọn)
 * @param {number[]} cols    Chỉ số cột cần tìm (mặc định tất cả)
 */
function simsTableSearch(inputId, tableId, countId, cols) {
    var input = document.getElementById(inputId);
    var table = document.getElementById(tableId);
    if (!input || !table) return;

    var countEl = countId ? document.getElementById(countId) : null;
    var emptyRow = table.querySelector('tr.empty-row');

    input.addEventListener('input', function () {
        var q = this.value.trim().toLowerCase();
        var rows = table.querySelectorAll('tbody tr:not(.empty-row)');
        var visible = 0;

        rows.forEach(function (row) {
            var cells = row.querySelectorAll('td');
            var text = '';
            if (cols && cols.length) {
                cols.forEach(function (ci) { if (cells[ci]) text += cells[ci].textContent + ' '; });
            } else {
                text = row.textContent;
            }
            var match = !q || text.toLowerCase().includes(q);
            row.style.display = match ? '' : 'none';
            if (match) visible++;
        });

        if (countEl) countEl.textContent = visible + ' kết quả';

        // show / hide empty-row
        if (emptyRow) {
            emptyRow.style.display = (visible === 0 && q) ? '' : 'none';
        }
    });
}

// ── Grade input live validation ────────────────────────────────────────────
function simsGradeInputs() {
    document.querySelectorAll('input.grade-input').forEach(function (el) {
        function validate() {
            var val = parseFloat(el.value);
            el.classList.remove('is-valid', 'is-invalid');
            if (el.value === '' || el.value === null) return;
            if (!isNaN(val) && val >= 0 && val <= 10) {
                el.classList.add('is-valid');
            } else {
                el.classList.add('is-invalid');
            }
        }
        el.addEventListener('input', validate);
        el.addEventListener('blur', validate);
        // validate on load if already has value
        if (el.value !== '') validate();
    });
}

// ── Course card search ─────────────────────────────────────────────────────
function simsCourseCardSearch(inputId, gridId, countId) {
    var input = document.getElementById(inputId);
    var grid  = document.getElementById(gridId);
    if (!input || !grid) return;

    var countEl  = countId ? document.getElementById(countId) : null;
    var emptyMsg = grid.querySelector('.empty-card');

    input.addEventListener('input', function () {
        var q = this.value.trim().toLowerCase();
        var cards = grid.querySelectorAll('.course-card');
        var visible = 0;

        cards.forEach(function (card) {
            var match = !q || card.textContent.toLowerCase().includes(q);
            card.style.display = match ? '' : 'none';
            if (match) visible++;
        });

        if (countEl) countEl.textContent = visible + ' môn';
        if (emptyMsg) emptyMsg.style.display = (visible === 0) ? '' : 'none';
    });
}

// ── Auto-init on DOM ready ─────────────────────────────────────────────────
document.addEventListener('DOMContentLoaded', function () {
    simsGradeInputs();
});
