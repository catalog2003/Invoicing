angular.module('Invoicing').directive('shipper', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ShipperModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openShipperModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentShipper = model ? angular.copy(model) : {};
                $('#ShipperDetailsModal').modal('show');
            };

            // Save
            $scope.ShipperSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateShipper/' + $scope.currentShipper.id
                    : '/Master/CreateShipper';

                $http.post(url, $scope.currentShipper).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Shipper Added');
                        $scope.onSuccess();
                        $('#ShipperDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add shipper');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openShipperModal(data);
                };
            }
        }
    };
});
