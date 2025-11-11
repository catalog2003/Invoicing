angular.module('Invoicing').directive('dischargeport', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/DischargePortModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openDischargePortModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentDischargePort = model ? angular.copy(model) : {};
                $('#DischargePortDetailsModal').modal('show');
            };

            // Save
            $scope.DischargePortSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateDischargePort/' + $scope.currentDischargePort.id
                    : '/Master/CreateDischargePort';

                $http.post(url, $scope.currentDischargePort).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Discharge Port Added');
                        $scope.onSuccess();
                        $('#DischargePortDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add discharge port');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openDischargePortModal(data);
                };
            }
        }
    };
});
