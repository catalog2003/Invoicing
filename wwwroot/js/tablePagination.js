angular.module('Innovative').directive('tablePagination', function () {
    return {
        restrict: 'E',
        scope: {
            dataset: '=',           // Input list
            filtered: '=',          // Filtered list after search (if applicable)
            pageSize: '=',          // Bound to model to allow control
            currentPage: '='        // Sync with outer scope if needed
        },
        template: `
            <div class="d-flex justify-content-between align-items-center mt-3 flex-wrap">
                <div class="form-group d-flex align-items-center mb-2">
                    <label class="me-2 mb-0">Show</label>
                    <select ng-model="pageSize" class="form-select w-auto me-2">
                        <option value="10">10</option>
                        <option value="25">25</option>
                        <option value="50">50</option>
                        <option ng-value="dataset.length">All</option>
                    </select>
                    <span>entries</span>
                </div>

                <ul class="pagination mb-2">
                    <li class="page-item" ng-class="{disabled: currentPage == 1}">
                        <a class="page-link" href="#" ng-click="prevPage()">« Prev</a>
                    </li>
                    <li class="page-item disabled">
                        <span class="page-link">Page {{ currentPage }} of {{ totalPages() }}</span>
                    </li>
                    <li class="page-item" ng-class="{disabled: currentPage >= totalPages()}">
                        <a class="page-link" href="#" ng-click="nextPage()">Next »</a>
                    </li>
                </ul>
            </div>
        `,
        link: function (scope) {
            scope.currentPage = scope.currentPage || 1;
            scope.pageSize = scope.pageSize || 10;

            scope.totalPages = function () {
                var size = parseInt(scope.pageSize) || scope.dataset.length;
                return Math.ceil((scope.filtered ? scope.filtered.length : scope.dataset.length) / size) || 1;
            };

            scope.nextPage = function () {
                if (scope.currentPage < scope.totalPages()) {
                    scope.currentPage++;
                }
            };

            scope.prevPage = function () {
                if (scope.currentPage > 1) {
                    scope.currentPage--;
                }
            };

            scope.$watch('filtered', function () {
                scope.currentPage = 1;
            });
        }
    };
});
