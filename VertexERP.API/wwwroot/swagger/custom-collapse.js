console.log("Document loaded:");

setTimeout(function () {
    const inventoryHeader = document.querySelector('#operations-tag-Procurement');

    if (inventoryHeader) {
        const isOpen = inventoryHeader.getAttribute('data-is-open') === 'true';

        if (isOpen) {
            const expandButton = inventoryHeader.querySelector('.expand-operation');
            expandButton.click();  
            console.log("Collapsing Inventory section");
        } else {
            console.log("Inventory section is already collapsed");
        }
    } else {
        console.log("Inventory header not found");
    }
}, 3000);