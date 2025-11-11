angular.module('Invoicing').directive('shippingline', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ShippingLineModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openShippingLineModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentShippingLine = model ? angular.copy(model) : {};
                $('#ShippingLineDetailsModal').modal('show');
            };

            // Save
            $scope.ShippingLineSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateShippingLine/' + $scope.currentShippingLine.id
                    : '/Master/CreateShippingLine';

                $http.post(url, $scope.currentShippingLine).then(function (response) {
                    if (response.data.success) {
                        toastr.success($scope.isEditing ? 'Shipping Line Updated' : 'Shipping Line Added');
                        $scope.onSuccess();
                        $('#ShippingLineDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to save Shipping Line');
                    }
                }, function () {
                    toastr.error('Error while saving Shipping Line');
                });
            };
        },
        link: function (scope, element, attrs) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openShippingLineModal(data);
                };
            }
        }
    };
});
