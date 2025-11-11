angular.module('Invoicing').directive('shipmenttype', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ShipmentTypeModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openShipmentTypeModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentShipmentType = model ? angular.copy(model) : {};
                $('#ShipmentTypeDetailsModal').modal('show');
            };

            // Save
            $scope.ShipmentTypeSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateShipmentType/' + $scope.currentShipmentType.id
                    : '/Master/CreateShipmentType';

                $http.post(url, $scope.currentShipmentType).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Shipment Type Added');
                        $scope.onSuccess();
                        $('#ShipmentTypeDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add shipment type');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openShipmentTypeModal(data);
                };
            }
        }
    };
});
