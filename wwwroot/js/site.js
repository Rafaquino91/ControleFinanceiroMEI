const searchInput = document.querySelector("[data-table-search]");
const serviceTableElement = document.querySelector("[data-service-table]");
const visibleCount = document.querySelector("[data-visible-count]");
const emptyState = document.querySelector("[data-empty-state]");
const monthFilter = document.querySelector("#mes");
const yearFilter = document.querySelector("#ano");
const clientFilter = document.querySelector("#cliente");
const deviceFilter = document.querySelector("#aparelho");
const minValueFilter = document.querySelector("#valorMinimo");
const maxValueFilter = document.querySelector("#valorMaximo");
const editModal = document.querySelector("#editarServicoModal");

if (window.DataTable) {
  DataTable.ext.errMode = "none";
}

if (serviceTableElement && window.DataTable) {
  const dataTable = new DataTable(serviceTableElement, {
    language: {
      decimal: ",",
      thousands: ".",
      emptyTable: "Nenhum serviço cadastrado",
      info: "Mostrando _START_ ate _END_ de _TOTAL_ registros",
      infoEmpty: "Mostrando 0 ate 0 de 0 registros",
      infoFiltered: "(filtrado de _MAX_ registros)",
      lengthMenu: "Mostrar _MENU_ registros",
      loadingRecords: "Carregando...",
      processing: "Processando...",
      zeroRecords: "Nenhum registro encontrado",
      paginate: {
        first: "Primeiro",
        last: "Último",
        next: "Próximo",
        previous: "Anterior"
      }
    },
    order: [[5, "desc"]],
    pageLength: 10,
    layout: {
      topStart: "pageLength",
      topEnd: null,
      bottomStart: "info",
      bottomEnd: "paging"
    },
    columnDefs: [
      { defaultContent: "", targets: "_all" },
      { orderable: false, targets: 6 }
    ]
  });

  DataTable.ext.search.push((settings, _data, dataIndex) => {
    if (settings.nTable !== serviceTableElement) {
      return true;
    }

    const row = settings.aoData[dataIndex]?.nTr;

    if (!row) {
      return true;
    }

    const rowMonth = row.dataset.mes;
    const rowYear = row.dataset.ano;
    const rowClient = normalizeSearch(row.dataset.cliente ?? "");
    const rowDevice = normalizeSearch(row.dataset.aparelho ?? "");
    const rowValue = Number.parseFloat(row.dataset.valor ?? "0");
    const selectedMonth = monthFilter?.value;
    const selectedYear = yearFilter?.value;
    const clientTerm = normalizeSearch(clientFilter?.value ?? "");
    const deviceTerm = normalizeSearch(deviceFilter?.value ?? "");
    const minValue = parseLocalizedNumber(minValueFilter?.value);
    const maxValue = parseLocalizedNumber(maxValueFilter?.value);
    const globalTerm = normalizeSearch(searchInput?.value ?? "");
    const rowSearch = normalizeSearch(row.dataset.search ?? "");

    return (!globalTerm || rowSearch.includes(globalTerm))
      && (!selectedMonth || rowMonth === selectedMonth)
      && (!selectedYear || rowYear === selectedYear)
      && (!clientTerm || rowClient.includes(clientTerm))
      && (!deviceTerm || rowDevice.includes(deviceTerm))
      && (minValue === null || rowValue >= minValue)
      && (maxValue === null || rowValue <= maxValue);
  });

  const drawTable = () => {
    dataTable.search("").draw();
    updateTableState(dataTable);
  };

  [searchInput, monthFilter, yearFilter, clientFilter, deviceFilter, minValueFilter, maxValueFilter]
    .filter(Boolean)
    .forEach((input) => {
      input.addEventListener("input", drawTable);
      input.addEventListener("change", drawTable);
    });

  dataTable.on("draw", () => updateTableState(dataTable));
  drawTable();
}

if (editModal) {
  editModal.addEventListener("show.bs.modal", (event) => {
    const button = event.relatedTarget;

    if (!button) {
      return;
    }

    setInputValue("#editId", button.dataset.editId);
    setInputValue("#editCliente", button.dataset.editCliente);
    setInputValue("#editAparelho", button.dataset.editAparelho);
    setInputValue("#editValor", button.dataset.editValor);
    setInputValue("#editLucro", button.dataset.editLucro);
    setInputValue("#editDataServico", button.dataset.editDataServico);
    setInputValue("#editDataPagamento", button.dataset.editDataPagamento);
  });
}

function updateTableState(dataTable) {
  const count = dataTable.rows({ filter: "applied" }).count();

  if (visibleCount) {
    visibleCount.textContent = count.toString();
  }

  if (emptyState) {
    emptyState.classList.toggle("d-none", count > 0);
  }
}

function normalizeSearch(value) {
  return value
    .trim()
    .toLocaleLowerCase("pt-BR")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/[r$\s.]/g, "")
    .replace(",", ".");
}

function parseLocalizedNumber(value) {
  if (!value) {
    return null;
  }

  const normalized = value
    .trim()
    .replace(/\./g, "")
    .replace(",", ".");
  const parsed = Number.parseFloat(normalized);

  return Number.isNaN(parsed) ? null : parsed;
}

function setInputValue(selector, value) {
  const input = document.querySelector(selector);

  if (input) {
    input.value = value ?? "";
  }
}
