angular.module('Invoicing').directive('originport', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/OriginPortModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openOriginPortModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentOriginPort = model ? angular.copy(model) : {};
                $('#OriginPortDetailsModal').modal('show');
            };

            // Save
            $scope.OriginPortSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateOriginPort/' + $scope.currentOriginPort.id
                    : '/Master/CreateOriginPort';

                $http.post(url, $scope.currentOriginPort).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Origin Port Added');
                        $scope.onSuccess();
                        $('#OriginPortDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add origin port');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openOriginPortModal(data);
                };
            }
        }
    };
});
