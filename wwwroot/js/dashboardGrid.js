window.dashboardGrid = {
    grid: null,

    init: function (dotNetHelper) {
        const gridElement = document.querySelector(".grid-stack");

        if (!gridElement || typeof GridStack === "undefined") {
            return;
        }

        if (this.grid) {
            this.grid.destroy(false);
            this.grid = null;
        }

        this.grid = GridStack.init({
            cellHeight: 90,
            margin: 12,
            float: true,
            animate: true,
            handle: ".widget-drag-handle",
            resizable: {
                handles: "e,se,s,sw,w"
            }
        }, gridElement);

        const saveLayout = () => {
            const layout = [];

            gridElement.querySelectorAll(".grid-stack-item").forEach(item => {
                const node = item.gridstackNode;

                if (!node) {
                    return;
                }

                const widgetId = parseInt(item.getAttribute("data-widget-id"));

                if (!Number.isInteger(widgetId)) {
                    return;
                }

                layout.push({
                    widgetId: widgetId,
                    x: node.x ?? 0,
                    y: node.y ?? 0,
                    width: node.w ?? 1,
                    height: node.h ?? 1
                });
            });

            dotNetHelper.invokeMethodAsync("SaveWidgetLayoutFromJs", layout);
        };

        this.grid.on("change", function () {
            saveLayout();
        });
    },

    destroy: function () {
        if (this.grid) {
            this.grid.destroy(false);
            this.grid = null;
        }
    }
};