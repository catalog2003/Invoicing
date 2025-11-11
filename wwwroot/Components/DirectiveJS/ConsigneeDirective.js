angular.module('Invoicing').directive('consignee', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ConsigneeModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openConsigneeModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentConsignee = model ? angular.copy(model) : {};
                $('#ConsigneeDetailsModal').modal('show');
            };

            // Save
            $scope.ConsigneeSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateConsignee/' + $scope.currentConsignee.id
                    : '/Master/CreateConsignee';

                $http.post(url, $scope.currentConsignee).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Consignee Added');
                        $scope.onSuccess();
                        $('#ConsigneeDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add consignee');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openConsigneeModal(data);
                };
            }
        }
    };
});
