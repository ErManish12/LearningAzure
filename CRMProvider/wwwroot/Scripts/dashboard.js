
function filterTable(status) {
    debugger;
    if (status === "All") {
        providerTable.column(10).search('').draw(); // clear filter
    } else {
        providerTable.column(10).search(status).draw();
    }
}