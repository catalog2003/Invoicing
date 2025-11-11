angular.module('Invoicing').directive('expensemaster', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ExpenseModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openExpenseModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentExpense = model ? angular.copy(model) : {};
                $('#ExpenseDetailsModal').modal('show');
            };

            // Save
            $scope.ExpenseSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateExpenseMaster/' + $scope.currentExpense.id
                    : '/Master/CreateExpenseMaster';

                $http.post(url, $scope.currentExpense).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Expense Added');
                        $scope.onSuccess();
                        $('#ExpenseDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add expense');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openExpenseModal(data);
                };
            }
        }
    };
});
